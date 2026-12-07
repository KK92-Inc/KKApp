// ============================================================================
// W2Inc, 2026, All Rights Reserved.
// See README in the root project for more information.
// ============================================================================
// See https://svelte.dev/docs/kit/types#app.d.ts
// for information about these interfaces
// ============================================================================

import type { Session } from '#lib/server/auth.ts';

// ============================================================================

declare global {
	namespace App {
		interface Locals {
			tz: string;
			session: Session;
		}
		interface PageData {
			tz: string;
			session: Session;
		}
		// interface Error {}
		// interface PageState {}
		// interface Platform {}
	}
}

export {};
