import argparse
import os
from pathlib import Path

from PIL import Image


SUPPORTED_EXTS = {".jpg", ".jpeg", ".png", ".bmp", ".tif", ".tiff"}


def convert_one(
    src_path: Path,
    dst_path: Path,
    *,
    quality: int,
    method: int,
    lossless: bool,
) -> None:
    dst_path.parent.mkdir(parents=True, exist_ok=True)

    with Image.open(src_path) as im:
        if im.mode in {"RGBA", "LA"}:
            save_kwargs = {}
        else:
            im = im.convert("RGB")
            save_kwargs = {}

        im.save(
            dst_path,
            format="WEBP",
            quality=quality,
            method=method,
            lossless=lossless,
            **save_kwargs,
        )


def iter_images(root: Path, recursive: bool):
    if root.is_file():
        yield root
        return

    if recursive:
        it = root.rglob("*")
    else:
        it = root.glob("*")

    for p in it:
        if p.is_file() and p.suffix.lower() in SUPPORTED_EXTS:
            yield p


def main() -> int:
    parser = argparse.ArgumentParser(description="Convert images to WebP")
    parser.add_argument("input", help="Input file or directory")
    parser.add_argument(
        "-o",
        "--output",
        default=None,
        help="Output directory (default: overwrite next to input / keep structure)",
    )
    parser.add_argument("-r", "--recursive", action="store_true", help="Recurse into subfolders")
    parser.add_argument("-q", "--quality", type=int, default=80, help="WebP quality (0-100). Default: 80")
    parser.add_argument("--method", type=int, default=6, help="WebP encoding method (0-6). Default: 6")
    parser.add_argument("--lossless", action="store_true", help="Use lossless WebP")
    parser.add_argument(
        "--delete-original",
        action="store_true",
        help="Delete original files after successful conversion",
    )

    args = parser.parse_args()

    in_path = Path(args.input).expanduser().resolve()
    if not in_path.exists():
        raise SystemExit(f"Input not found: {in_path}")

    out_dir = Path(args.output).expanduser().resolve() if args.output else None

    converted = 0
    skipped = 0

    for src in iter_images(in_path, args.recursive):
        if src.suffix.lower() not in SUPPORTED_EXTS:
            skipped += 1
            continue

        if out_dir is None:
            dst = src.with_suffix(".webp")
        else:
            base = in_path if in_path.is_dir() else in_path.parent
            rel = src.relative_to(base)
            dst = out_dir / rel
            dst = dst.with_suffix(".webp")

        if dst.exists() and dst.stat().st_mtime >= src.stat().st_mtime:
            skipped += 1
            continue

        convert_one(src, dst, quality=args.quality, method=args.method, lossless=args.lossless)
        converted += 1

        if args.delete_original:
            try:
                os.remove(src)
            except OSError:
                pass

    print(f"Converted: {converted}")
    print(f"Skipped:   {skipped}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
