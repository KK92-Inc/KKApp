<script lang="ts">
	import Button from '#lib/components/button/button.svelte';
	import { getMode } from '#lib/hooks/mode.svelte.ts';
	import { Moon, Sun, LogIn } from '@lucide/svelte';
	import { fade, slide } from 'svelte/transition';

	const quotes = [
		{ text: 'If you complain too much about the tool, you should make one from scratch', author: 'Terry A Davis' },
		{ text: 'Education is not the filling of a pail, but the lighting of a fire.', author: 'W.B. Yeats' },
		{ text: 'The mind is not a vessel to be filled, but a fire to be kindled.', author: 'Plutarch' },
		{ text: 'The only way to do great work is to love what you do.', author: 'Steve Jobs' },
		{ text: 'In the middle of difficulty lies opportunity.', author: 'Albert Einstein' },
		{ text: "An idiot admires complexity, a genius admires simplicity.", author: 'Terry A Davis' },
		{ text: "Stay Hungry, Stay foolish.", author: 'Steve Jobs' },
		{ text: "Developers! Developers! Developers! Developers! Developers! Developers! Developers!", author: 'Steve Ballmer' }
	];

	let index = $state(0);
	let qoute = $derived(quotes[index]);
	$effect(() => {
		let interval = setInterval(() => {
			index = Math.floor(Math.random() * quotes.length);
		}, 4000);

		return () => {
			clearInterval(interval);
		};
	});

	const mode = getMode();
</script>

<div
	class="grid min-h-dvh grid-cols-[var(--padding)_1px_1fr_1px_var(--padding)] grid-rows-[var(--padding)_1px_1fr_1px_var(--padding)] [--padding:--spacing(4)] sm:[--padding:--spacing(10)]"
>
	<div
		class="relative col-span-5 col-start-1 row-start-2 bg-black/10 before:absolute before:inset-x-0 before:-inset-y-2 before:content-[''] dark:bg-white/10"
	></div>
	<div
		class="relative col-span-5 col-start-1 row-start-4 bg-black/10 before:absolute before:inset-x-0 before:-inset-y-2 before:content-[''] dark:bg-white/10"
	></div>
	<div
		class="relative col-start-2 row-span-5 row-start-1 bg-black/10 before:absolute before:-inset-x-2 before:inset-y-0 before:content-[''] dark:bg-white/10"
	></div>
	<div
		class="relative col-start-4 row-span-5 row-start-1 bg-black/10 before:absolute before:-inset-x-2 before:inset-y-0 before:content-[''] dark:bg-white/10"
	></div>
	<div
		class="relative -right-1 -bottom-1 col-start-1 row-start-1 size-1.75 place-self-end rounded border border-black/10 bg-white dark:border-white/10 dark:bg-neutral-950"
	></div>
	<div
		class="relative -bottom-1 -left-1 col-start-5 row-start-1 size-1.75 self-end justify-self-start rounded border border-black/10 bg-white dark:border-white/10 dark:bg-neutral-950"
	></div>
	<div
		class="relative -top-1 -right-1 col-start-1 row-start-5 size-1.75 self-start justify-self-end rounded border border-black/10 bg-white dark:border-white/10 dark:bg-neutral-950"
	></div>
	<div
		class="relative -top-1 -left-1 col-start-5 row-start-5 size-1.75 place-self-start rounded border border-black/10 bg-white dark:border-white/10 dark:bg-neutral-950"
	></div>
	<div class="col-start-3 row-start-3 flex flex-col gap-16 p-4 sm:p-10">
		<header class="flex items-center justify-between">
			<!-- <WhiteLabel /> -->
			 Label
		</header>

		<main class="flex-1">
			<div class="grid h-full content-end">
				<h1
					class="max-w-7xl text-[min(8.5vw,128px)]/[1] font-[450] tracking-tighter text-black dark:text-white"
					in:fade={{ delay: 0 }}
				>
					Be your own Future
				</h1>
				{#key index}
					<p
						class="mt-7 max-w-2xl text-lg/8 text-neutral-700 sm:text-xl/9 md:text-2xl/10 dark:text-neutral-400"
						transition:slide
					>
						"{qoute.text}" <span class="text-neutral-500">— {qoute.author}</span>
					</p>
				{/key}
				<div class="mt-10 flex flex-col gap-10 md:flex-row md:items-end md:justify-between">
					<form class="flex gap-4">
						<Button variant="outline" size="icon" class="size-12" onclick={() => {
							if (mode.current === 'dark') mode.current = 'light'
							else mode.current = 'dark'
						}}>
							<Sun class="dark:scale-0 dark:-rotate-90" />
							<Moon class="absolute scale-0 dark:scale-100 dark:rotate-0" />
							<span class="sr-only">Toggle theme</span>
						</Button>
						<Button type="submit" class="flex h-12 w-36 items-center gap-2">
							Signin <LogIn class="size-4" />
						</Button>
					</form>
				</div>
			</div>
		</main>
	</div>
</div>
