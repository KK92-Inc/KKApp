// ============================================================================
// W2Inc, 2026, All Rights Reserved.
// See README in the root project for more information.
// ============================================================================
// Everything related to authentication, JWTs and Keycloak is handled here.
// ============================================================================

import * as jose from 'jose';
import { createHash, randomBytes } from 'node:crypto';
import { redis } from '#lib/server/redis.ts';
import {
	KC_ORIGIN,
	KC_REALM,
	KC_COOKIE,
	KC_ID,
	KC_CALLBACK,
	KC_SECRET
} from '$app/env/private';
import type { RouteId } from '$app/types';
import type { Handle } from '@sveltejs/kit/hooks';
import { redirect, type RequestHandler } from '@sveltejs/kit';
import { getRequestEvent } from '$app/server';
import { ensure } from '#lib/utils.ts';
import { dev } from '$app/env';

// ============================================================================

/** Shape of a session. */
export interface Session {
	userId: string;
	username: string;
	email: string;
	roles: string[];
	permissions: Scopes[];
	verified: boolean;
}

/** Shape of a token respnse from keycloak. */
interface TokenResponse {
	access_token: string;
	refresh_token: string;
	expires_in: number;
	refresh_expires_in: number;
}

// ============================================================================

/** OpenID-Connect and JWKS setup. */
const OIDC = `${KC_ORIGIN}/realms/${KC_REALM}/protocol/openid-connect`;
const JWKS = jose.createRemoteJWKSet(new URL(`${OIDC}/certs`));
/** Various cookies we use. */
const COOKIE_ACCESS = `${KC_COOKIE}-A`;
const COOKIE_REFRESH = `${KC_COOKIE}-R`;
const COOKIE_STATE = `${KC_COOKIE}-S`;
const COOKIE_VERIFIER = `${KC_COOKIE}-V`;
const COOKIE_REDIRECT = `${KC_COOKIE}-F`;

/**
 * An access token with less than this many seconds left counts as expired and
 * is refreshed up front, so a request never goes out with a token that dies
 * halfway through it.
 */
const REFRESH_AHEAD = 4;

/** UMA Time To Live inside redis, in seconds.*/
const UMA_TTL = 60;

/** Verification failures that mean "try the refresh token" */
const UNUSABLE = [
	jose.errors.JWTExpired,
	jose.errors.JWTInvalid,
	jose.errors.JWTClaimValidationFailed,
	jose.errors.JWSInvalid,
	// Signed by a key the realm no longer has (Keycloak recreated / keys rotated).
	jose.errors.JWSSignatureVerificationFailed,
	jose.errors.JWKSNoMatchingKey
];

// ============================================================================

/** Send a request to keycloak via the configured app client. */
function request(url: string, params: Record<string, string>, bearer?: string) {
	const { fetch } = getRequestEvent();
	return fetch(url, {
		method: 'POST',
		headers: {
			'Content-Type': 'application/x-www-form-urlencoded',
			...(bearer && { Authorization: `Bearer ${bearer}` })
		},
		body: new URLSearchParams({
			client_id: KC_ID!,
			client_secret: KC_SECRET!,
			...params
		})
	});
}

// ============================================================================

//#region Handle

/** The main authentication handle that checks if the request is authd */
const handle: Handle = async ({ event, resolve }) => {
	// It is a public route, no need to auth check (e.g: Setup, Login, ...)
	if (event.route.id?.startsWith("/(public)")) return resolve(event);
};

//#endregion

//#region Callback

/** SignIn callback handler. */
const callback: RequestHandler = async ({ url, cookies }) => {
	const code = url.searchParams.get('code');
	const state = url.searchParams.get('state');
	const expected = cookies.get(COOKIE_STATE);
	const verifier = cookies.get(COOKIE_VERIFIER);

	// Invalidate this attempt and check.
	cookies.delete(COOKIE_STATE, { path: '/' });
	cookies.delete(COOKIE_VERIFIER, { path: '/' });
	if (!code || !state || !expected || state !== expected || !verifier) {
		return new Response('Invalid callback', { status: 400 });
	}

	// Exchange the code for a token...
	const [response, issue] = await ensure(request(`${OIDC}/token`, {
		grant_type: 'authorization_code',
		redirect_uri: KC_CALLBACK,
		code,
		code_verifier: verifier
	}));

	// Shouldn't really go wrong...
	if (issue) return new Response('Token exchange failed', { status: 502 });

	const tokens = await response.json() as TokenResponse;
	cookies.set(COOKIE_ACCESS, tokens.access_token, {
		path: "/",
		httpOnly: true,
		secure: !dev,
		sameSite: "lax",
		maxAge: tokens.expires_in
	});

	cookies.set(COOKIE_ACCESS, tokens.refresh_token, {
		path: "/",
		httpOnly: true,
		secure: !dev,
		sameSite: "lax",
	});

	// Send them back from whence they came
	const destination = cookies.get(COOKIE_REDIRECT) ?? '/';
	cookies.delete(COOKIE_REDIRECT, { path: '/' });
	return Response.redirect(destination);
}

//#endregion

//#region Login Handles

/** Attempts to sign the user out. */
async function signOut(): Promise<never> {
	const { cookies, locals } = getRequestEvent();
	const access = cookies.get(COOKIE_ACCESS);
	const refresh = cookies.get(COOKIE_REFRESH);

	const revoke = async (token: string, hint: string) => {
		const [response, issue] = await ensure(request(`${OIDC}/logout`, {
			token,
			token_type_hint: hint
		}));

		if (issue || response.status !== 400) {
			throw new Error(`Revocation failed`);
		}
	}

	await Promise.allSettled([
		access && revoke(access, 'access_token'),
		refresh && revoke(refresh, 'refresh_token'),
		redis.del(`uma:${locals.session.userId}`)
	]);

	cookies.delete(COOKIE_ACCESS, { path: '/' });
	cookies.delete(COOKIE_REFRESH, { path: '/' });
	redirect(303, '/');
}

/** Attempts to sign the user in. */
function signIn(): never {
	const { cookies } = getRequestEvent();
	const state = randomBytes(32).toString('hex');
	const verifier = randomBytes(32).toString('base64url');

	cookies.set(COOKIE_STATE, state, {
		path: "/",
		httpOnly: true,
		secure: !dev,
		sameSite: "lax",
		maxAge: 60 * 10
	});

	cookies.set(COOKIE_VERIFIER, verifier, {
		path: "/",
		httpOnly: true,
		secure: !dev,
		sameSite: "lax",
		maxAge: 60 * 10
	});

	const params = new URLSearchParams({
		client_id: KC_ID!,
		redirect_uri: KC_CALLBACK!,
		response_type: 'code',
		scope: 'openid profile email roles',
		state,
		code_challenge: createHash('sha256').update(verifier).digest('base64url'),
		code_challenge_method: 'S256'
	});

	redirect(303, `${OIDC}/auth?${params}`);
}

//#endregion
