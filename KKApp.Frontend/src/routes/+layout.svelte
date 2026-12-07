<script lang="ts">
	import './layout.css';
	import favicon from '#lib/assets/favicon.svg';
	import type { LayoutProps } from './$types';
	import { ModeContext, setMode } from '#lib/hooks/mode.svelte.ts';

	let { children }: LayoutProps = $props();
	setMode(new ModeContext());
</script>

<svelte:head>
	<link rel="icon" href={favicon} />
	<meta name="theme-color" content="dark" />
</svelte:head>

{@render children()}
