// ============================================================================
// W2Inc, 2026, All Rights Reserved.
// See README in the root project for more information.
// ============================================================================

import { building } from '$app/env';
import { VALKEY_HOST, VALKEY_PASSWORD, VALKEY_PORT } from "$app/env/private"

// ============================================================================

export const redis = new Bun.RedisClient(
	building
		? `redis://:${VALKEY_PASSWORD}@${VALKEY_HOST}:${VALKEY_PORT}`
		: ""
);
