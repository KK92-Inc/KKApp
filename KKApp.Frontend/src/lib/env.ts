// ============================================================================
// W2Inc, 2026, All Rights Reserved.
// See README in the root project for more information.
// ============================================================================

import * as v from "valibot";
import { defineEnvVars } from '@sveltejs/kit/env';

// ============================================================================

export const variables = defineEnvVars({
	// General
	BACKEND_HTTP: { schema: v.pipe(v.string(), v.url()) },
	// Valkey / Redis
	VALKEY_HOST: { schema: v.string() },
	VALKEY_PORT: { schema: v.pipe(v.string(), v.transform(Number), v.integer()) },
	VALKEY_PASSWORD: { schema: v.string() },
	// S3 / Object Storage
	S3_HOST: { schema: v.string() },
	S3_KEY: { schema: v.string() },
	S3_PASSWORD: { schema: v.string() },
	// Keycloak / Authentication
	KC_ID: { schema: v.fallback(v.string(), 'intra') },
	KC_REALM: { schema: v.fallback(v.string(), 'student') },
	KC_SECRET: { schema: v.string() },
	KC_ORIGIN: { schema: v.fallback(v.string(), 'http://localhost:8080') },
	KC_COOKIE: { schema: v.fallback(v.string(), 'kc.session') },
	KC_CALLBACK: { schema: v.fallback(v.string(), '/auth/callback') }
});
