---
name: filesystem-safety
description: Use when designing, implementing, or reviewing scanning, copying, moving, destination selection, approval, or rollback behavior.
---

# Filesystem safety workflow

1. Trace the caller, application abstraction, and concrete adapter before changing filesystem behavior.
2. Normalize input with `Path.GetFullPath`; validate the source and destination boundaries, existence requirements, and path traversal cases before use.
3. Keep scanning read-only. Do not follow symbolic links or reparse points by default; handle inaccessible entries and cancellation explicitly.
4. Detect destination conflicts before writing. Never overwrite or automatically delete.
5. Require explicit approval before modifications unless an existing, narrowly scoped automatic policy authorizes the operation.
6. For cross-volume operations, copy to a safe staging destination, verify integrity, record a manifest, then commit without removing the original. Preserve recovery information for interruptions and rollback.
7. Keep AI recommendations as untrusted data: validate and constrain them before use; AI must not perform filesystem operations.
8. Test with isolated temporary directories, including traversal, missing/inaccessible entries, collisions, cancellation, and rollback as relevant. Never target a real user drive in tests.
9. Inspect the diff for changes to files outside the requested scope and report unresolved safety assumptions.
