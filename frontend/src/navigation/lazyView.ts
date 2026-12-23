import React from 'react';

export function lazyNamedView<T extends React.ComponentType<any>>(
  loader: () => Promise<Record<string, any>>,
  exportName: string
): React.LazyExoticComponent<T> {
  return React.lazy(async () => {
    const mod = await loader();
    const Component = mod[exportName] || mod.default;
    return { default: Component as T };
  });
}
