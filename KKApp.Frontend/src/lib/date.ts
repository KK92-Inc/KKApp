// ============================================================================
// W2Inc, 2026, All Rights Reserved.
// See README in the root project for more information.
// ============================================================================
// Thin wrapper for handling, parsing, and readin ISO 8601 dates.
// ============================================================================

import { page } from '$app/state';
import { DateFormatter, now, parseAbsolute } from '@internationalized/date';

// ============================================================================

export type DateStyle = keyof typeof VARIANTS;

// ============================================================================

const LOCALE = "en-us"
const VARIANTS = {
	/** Jan 5, 2026, 2:30 PM */
	datetime: { dateStyle: 'medium', timeStyle: 'short' },
	/** January 5, 2026 at 2:30 PM */
	datetimeLong: { dateStyle: 'long', timeStyle: 'short' },
	/** Jan 5, 2026 */
	date: { dateStyle: 'medium' },
	/** January 5, 2026 */
	dateLong: { dateStyle: 'long' },
	/** 2:30 PM */
	time: { timeStyle: 'short' }
} as const satisfies Record<string, Intl.DateTimeFormatOptions>;

const UNITS: [Intl.RelativeTimeFormatUnit, number][] = [
	['year', 31_536_000],
	['month', 2_592_000],
	['day', 86_400],
	['hour', 3_600],
	['minute', 60]
];

const formatters = new Map<string, DateFormatter>();
function get(style: DateStyle): DateFormatter {
	const { tz } = page.data;
	const key = `${tz}|${style}`;

	let formatter = formatters.get(key);
	if (!formatter) {
		formatters.set(key, (formatter = new DateFormatter(LOCALE, {
			...VARIANTS[style],
			timeZone: tz
		})));
	}

	return formatter;
}

// ============================================================================

export default {
	/** The current UTC time. */
	now: () => now("UTC").toAbsoluteString(),
	/**
	 * Parse a value and convert to UTC.
	 * @param value The value to parse.
	 * @returns The UTC DateTime.
	 */
	parse: (value: string) => parseAbsolute(value, "UTC"),
	/**
	 * Parse a value and convert to UTC. Then check if it is in the past.
	 * @param value The value to parse.
	 * @returns The UTC DateTime.
	 */
	past: (value: string) => parseAbsolute(value, "UTC").compare(now("UTC")) <= 0,
	/**
	 * Parse a value and convert to UTC. Then check if it is in the future.
	 * @param value The value to parse.
	 * @returns The UTC DateTime.
	 */
	future: (value: string) => parseAbsolute(value, "UTC").compare(now("UTC")) > 0,
	/**
	 * Parse a value and check if it is today.
	 * @param value The value to parse.
	 * @returns Whether the date is today.
	 */
	present: (value: string) => {
		const today = now("UTC");
		const date = parseAbsolute(value, "UTC");
		return date.year === today.year && date.month === today.month && date.day === today.day;
	},
	/**
	 * Parse both values and convert them to UTC. Then check if they are the same.
	 * @param a The value to parse.
	 * @param b The value to parse.
	 * @returns If they are equal.
	 */
	equal: (a?: string | null, b?: string | null) => {
		if (!a || !b) return !a && !b;
		return parseAbsolute(a, "UTC").compare(parseAbsolute(b, "UTC")) === 0;
	},
	/**
	 * A moment in the instance's locale and timezone.
	 * Missing values come out as `fallback`.
	 *
	 * @param value The date-string to format.
	 * @param style The style of formatting
	 * @param fallback What to provide as fallback.
	 * @returns Either fallback or the formatted date-string.
	 */
	format: (value?: string | null, style: DateStyle = 'datetime', fallback = '-') => {
		if (!value) return fallback;
		return get(style).format(parseAbsolute(value, "UTC").toDate());
	},
	/**
	 * Converts a ISO String to relative wording, "in 3 days", "yesterday", ...
	 * @param iso A valid ISO 8601 date as a string.
	 * @returns The relative wording of that date.
	 */
	relative: (iso: string) => {
		// The library has no relative formatter.
		// So only the distance (in ms) comes from it.
		const seconds = parseAbsolute(iso, "UTC").compare(now("UTC")) / 1000;
		const relative = new Intl.RelativeTimeFormat(LOCALE, { numeric: 'auto' });

		for (const [unit, size] of UNITS) {
			if (Math.abs(seconds) >= size)
				return relative.format(Math.round(seconds / size), unit);
		}

		return relative.format(Math.round(seconds), 'second');

	}
}
