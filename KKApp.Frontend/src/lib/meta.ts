// ============================================================================
// W2Inc, 2026, All Rights Reserved.
// See README in the root project for more information.
// ============================================================================
// Custom route / page metadata entry handling.
// Some pages might need to record some sort of meta data (icons, labels, ...)
// This file handles all that.
// ============================================================================

import { dev } from "$app/env";
import type { RouteId } from "$app/types";

// ============================================================================

/** A meta entry. At the bare minimum records what scopes it needs */
export type MetaData = { scopes?: Scopes[] } & Record<string, unknown>;
/**
 * Object that stores the meta data entries.
 * ```json
 * '/(app)/reviews': {
 * 		icon: HeartHandshake,
 *		label: 'Reviews',
 *		scopes: ['reviews:read']
 *	},
 * ```
 */
export type MetaRoutes = Partial<Record<RouteId, MetaData>>
export type Meta = typeof meta;
export type MetaForRoute<R extends keyof Meta> = Meta[R];

// ============================================================================

// Collect every `index.meta.ts` under src/routes.
const modules = import.meta.glob<MetaRoutes>('/src/routes/**/index.meta.ts', {
	eager: true,
	import: 'Meta'
});

const meta = ((sources: Record<string, MetaRoutes>): MetaRoutes => {
	const merged: MetaRoutes = {};

	for (const [file, record] of Object.entries(sources)) {
		for (const [route, entry] of Object.entries(record) as [RouteId, MetaData][]) {
			if (dev && route in merged) {
				throw new Error(`Duplicate route meta for "${route}" (again in ${file})`);
			}
			merged[route] = entry;
		}
	}

	return merged;
})(modules);

// ============================================================================


export const MetaData = {
	meta,
	get: (key: RouteId): MetaData | undefined => {
		let length = -1;
		let match: MetaData | undefined;

		for (const [route, entry] of Object.entries(meta)) {
			const nested = key.startsWith(`${route}/`)
			if ((key === route || nested) && route.length > length) {
				match = entry;
				length = route.length;
			}
		}

		return match;
	}
};
