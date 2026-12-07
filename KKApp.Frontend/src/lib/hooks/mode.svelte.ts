// ============================================================================
// W2Inc, 2026, All Rights Reserved.
// See README in the root project for more information.
// ============================================================================

import { createContext } from 'svelte';
import { MediaQuery } from 'svelte/reactivity';

// ============================================================================

/** The supported color-schemes */
export type Modes = 'light' | 'dark';
/** Context class that stores the current state of the color mode */
export class ModeContext {
	private dark = new MediaQuery('(prefers-color-scheme: dark)', false);
	private value = $derived<Modes>(this.dark ? 'dark' : 'light');

	constructor() {
		if (typeof localStorage === 'undefined') return;

		const stored = localStorage.getItem("mode");
		if (stored === 'light' || stored === 'dark') {
			this.value = stored;
		}
	}

	public set current(v: Modes | 'system') {
		if (v === 'system') {
			this.value = this.dark ? 'dark' : 'light'
		} else {
			this.value = v;
		}

		localStorage.setItem("mode", v);
		const root = document.documentElement;
		root.classList.toggle('dark', this.value === 'dark');
		root.style.colorScheme = this.value;
	}

	public get current(): Modes {
		return this.value
	}
}

// ============================================================================

export const [getMode, setMode] = createContext<ModeContext>();
