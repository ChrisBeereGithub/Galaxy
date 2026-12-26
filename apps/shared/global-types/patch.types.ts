export type NullablePatch<T> = {
  [Property in keyof T]?: T[Property] | null;
};
