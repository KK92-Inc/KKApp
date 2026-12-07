// ============================================================================
// W2Inc, 2026, All Rights Reserved.
// See README in the root project for more information.
// ============================================================================

import type { Attachment } from "svelte/attachments";

// ============================================================================

/**
 * Teleport the given element to the target.
 * @param id The target id.
 * @returns
 */
export default function teleport(id: string): Attachment {
	return (element: Element) => {
		$effect(() => {
			const target = document.getElementById(id);
			if (!target || !target.parentNode) {
				return;
			}

			target.appendChild(element);

			return () => {
				element.remove()
			};
		})
	};
}
