// Vortex ERP - VortexComponentSkeleton Component
// Clean Code & SOLID modularity (< 400 lines)

import React from 'react';
import { type VortexThemeTokens } from '../vortex-tokens';
import { useVortexTheme } from '../VortexThemeContext';

export interface VortexComponentSkeletonProps {
  type?: 'kpi' | 'monitor' | 'axle' | 'table';
  rows?: number;
  tokens?: VortexThemeTokens;
}

export const VortexComponentSkeleton: React.FC<VortexComponentSkeletonProps> = ({
  type = 'kpi',
  rows = 4,
  tokens: propTokens,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const tokens = propTokens || ctxTokens;

  if (type === 'kpi') {
    return (
      <div
        className="p-3.5 border rounded-[6px] space-y-3"
        style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
        aria-busy="true"
      >
        <div className="flex items-center justify-between">
          <div className="h-3 w-24 rounded vortex-skeleton" />
          <div className="h-4 w-12 rounded vortex-skeleton" />
        </div>
        <div className="h-7 w-32 rounded vortex-skeleton" />
        <div
          className="flex items-end justify-between pt-2 border-t"
          style={{ borderColor: tokens.borderDefault }}
        >
          <div className="h-3 w-20 rounded vortex-skeleton" />
          <div className="flex items-end gap-1 h-5">
            {[45, 75, 60, 90, 70, 95].map((h, i) => (
              <div
                key={i}
                className="w-1.5 rounded-t vortex-skeleton"
                style={{ height: `${h}%` }}
              />
            ))}
          </div>
        </div>
      </div>
    );
  }

  if (type === 'monitor' || type === 'axle') {
    return (
      <div
        className="p-4 border rounded-[6px] space-y-3"
        style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
        aria-busy="true"
      >
        <div
          className="flex items-center justify-between pb-2 border-b"
          style={{ borderColor: tokens.borderDefault }}
        >
          <div className="space-y-1.5">
            <div className="h-3 w-28 rounded vortex-skeleton" />
            <div className="h-4 w-44 rounded vortex-skeleton" />
          </div>
          <div className="h-6 w-20 rounded vortex-skeleton" />
        </div>
        <div className="grid grid-cols-1 sm:grid-cols-3 gap-2.5">
          {[1, 2, 3].map((item) => (
            <div
              key={item}
              className="p-3 rounded border space-y-2"
              style={{ borderColor: tokens.borderDefault }}
            >
              <div className="h-2.5 w-16 rounded vortex-skeleton" />
              <div className="h-6 w-20 rounded vortex-skeleton" />
              <div className="h-2 w-full rounded vortex-skeleton" />
            </div>
          ))}
        </div>
      </div>
    );
  }

  return (
    <div
      className="p-4 border rounded-[6px] space-y-2.5"
      style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
      aria-busy="true"
    >
      <div
        className="flex items-center justify-between pb-2 border-b"
        style={{ borderColor: tokens.borderDefault }}
      >
        <div className="h-4 w-40 rounded vortex-skeleton" />
        <div className="h-6 w-24 rounded vortex-skeleton" />
      </div>
      {Array.from({ length: rows }).map((_, idx) => (
        <div
          key={idx}
          className="grid grid-cols-4 gap-2.5 py-2 border-b last:border-b-0"
          style={{ borderColor: tokens.borderDefault }}
        >
          <div className="h-4 rounded vortex-skeleton" />
          <div className="h-4 rounded vortex-skeleton col-span-2" />
          <div className="h-4 rounded vortex-skeleton" />
        </div>
      ))}
    </div>
  );
};

