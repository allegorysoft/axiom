import { isUntypedNode } from "@microsoft/kiota-abstractions";

export function unwrapUntypedNode(value: unknown): unknown {
  if (isUntypedNode(value)) {
    return unwrapUntypedNode(value.getValue());
  }

  if (Array.isArray(value)) {
    return value.map((item) => unwrapUntypedNode(item));
  }

  if (value !== null && typeof value === 'object') {
    return Object.fromEntries(
      Object.entries(value).map(([key, item]) => [
        key,
        unwrapUntypedNode(item),
      ]),
    );
  }

  return value;
}
