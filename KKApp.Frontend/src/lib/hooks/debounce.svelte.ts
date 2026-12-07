// ============================================================================
// W2Inc, 2026, All Rights Reserved.
// See README in the root project for more information.
// ============================================================================

/**
 * Debounce a given function
 * @param fn The function to execute
 * @param wait The timeout to wait until it should invoke
 * @returns The function and a method to invalidate the debounce.
 */
export default function useDebounce<Args extends unknown[]>(
	fn: (...args: Args) => void,
	wait = 500
) {
	let timeout = $state<ReturnType<typeof setTimeout> | null>(null);
	const debounced = (...args: Args) => {
		if (timeout !== null) {
			clearTimeout(timeout);
		}
		timeout = setTimeout(() => {
			fn(...args);
		}, wait);
	};
	debounced.destroy = () => {
		if (timeout !== null) {
			clearTimeout(timeout);
			timeout = null;
		}
	};
	return {
		get fn() {
			return debounced;
		},
		destroy: () => debounced.destroy()
	};
}
