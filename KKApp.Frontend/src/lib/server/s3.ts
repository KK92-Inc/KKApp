// ============================================================================
// W2Inc, 2026, All Rights Reserved.
// See README in the root project for more information.
// ============================================================================
// S3 Utilities, handles image resizing, uploading ...
// Any image is and always will be converted to webp for convenience.
// ============================================================================

import { ensure } from "#lib/utils.ts";
import { BODY_SIZE_LIMIT, S3_HOST } from "$app/env/private";

// ============================================================================

export const MAX_IMAGE_PIXELS = 4096 * 4096; // decompression-bomb guard
export const SUPPORTED = [
	'image/png', 'image/jpeg',
	'image/gif', 'image/webp'
] as const;

// ============================================================================

function parse(b64: string): Buffer {
	const match = /^data:([\w/+.-]+);base64,(.+)$/.exec(b64);
	if (!match) throw new Error('Invalid data URL');

	const [, mime, base64] = match;
	if (!SUPPORTED.includes(mime as (typeof SUPPORTED)[number])) {
		throw new Error(`Unsupported image type: ${mime}`);
	}

	const buffer = Buffer.from(base64, 'base64');
	if (buffer.byteLength === 0) throw new Error('Empty image payload');
	if (buffer.byteLength > BODY_SIZE_LIMIT) throw new Error('Image too large');
	return buffer;
}

// ============================================================================

export interface S3Options {
	width: number;   // resize target
	height?: number;  // defaults to `width` (square)
	quality?: number; // webp quality
}

export function useS3Storage(bucket: string) {
	const key = (id: string) => `${id}.webp`;
	const basics: S3Options = { width: 512, height: 512, quality: 75 };

	return {
		/**
		 * Write the base64 url data to the bucket.
		 * @param id The given ID for the image.
		 * @param b64 The base64 data.
		 */
		async write(id: string, b64: string, opts?: S3Options): Promise<string> {
			const { width, height, quality } = opts ?? basics;

			const buffer = parse(b64);
			const pipeline = new Bun.Image(buffer, { maxPixels: MAX_IMAGE_PIXELS })
				.resize(width, height, { fit: 'inside', withoutEnlargement: true })
				.webp({ quality });

			const file = Bun.s3.file(key(id), { bucket, endpoint: S3_HOST });
			await ensure(pipeline.write(file));
			return `${S3_HOST}/${bucket}/${key(id)}`;
		},
		/**
		 * Gets a S3 File.
		 * @param id The ID to get.
		 */
		async get(id: string) {
      return Bun.s3.file(key(id), { bucket });
    },
		/**
		 * Deletes a S3 File.
		 * @param id The ID to delete.
		 */
		async delete(id: string): Promise<void> {
      await Bun.s3.file(key(id), { bucket }).delete().catch(() => {});
    }
	};
}
