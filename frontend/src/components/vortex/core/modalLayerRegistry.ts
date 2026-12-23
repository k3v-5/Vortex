import { createContext, useContext, useSyncExternalStore } from 'react';

export const VortexModalContext = createContext<boolean>(false);

export function useIsInsideVortexModal(): boolean {
  return useContext(VortexModalContext);
}

let openModalCount = 0;
let currentMaxLayer = 0;
const listeners = new Set<() => void>();

function notifyListeners(): void {
  listeners.forEach((listener) => listener());
}

function subscribe(listener: () => void): () => void {
  listeners.add(listener);
  return () => {
    listeners.delete(listener);
  };
}

export function getOpenModalCount(): number {
  return openModalCount;
}

export function allocateModalLayer(): number {
  currentMaxLayer += 1;
  return currentMaxLayer;
}

export function registerOpenModal(): () => void {
  openModalCount += 1;
  notifyListeners();

  let released = false;
  return () => {
    if (released) return;
    released = true;
    openModalCount = Math.max(0, openModalCount - 1);
    if (openModalCount === 0) {
      currentMaxLayer = 0;
    }
    notifyListeners();
  };
}

export function useHasOpenModal(): boolean {
  return useSyncExternalStore(
    subscribe,
    () => openModalCount > 0,
    () => false
  );
}
