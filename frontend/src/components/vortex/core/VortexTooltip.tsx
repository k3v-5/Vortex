// Vortex ERP - VortexTooltip Component
// Clean Code & SOLID modularity (< 400 lines)

import React, { useEffect, useState } from 'react';
import { createPortal } from 'react-dom';
import { type VortexThemeTokens } from '../vortex-tokens';
import { useVortexTheme } from '../VortexThemeContext';

export interface VortexTooltipProps {
  content?: React.ReactNode;
  subtext?: React.ReactNode;
  badge?: string | null;
  position?: 'top' | 'bottom' | 'left' | 'right';
  tokens?: VortexThemeTokens;
  children: React.ReactNode;
}

export const VortexTooltip: React.FC<VortexTooltipProps> = ({
  content,
  subtext,
  badge,
  position = 'top',
  tokens: propTokens,
  children,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const tokens = propTokens || ctxTokens;
  const [visible, setVisible] = useState(false);

  if (!content) return <>{children}</>;

  const posClasses: Record<string, string> = {
    top: 'bottom-full left-1/2 -translate-x-1/2 mb-2',
    bottom: 'top-full left-1/2 -translate-x-1/2 mt-2',
    left: 'right-full top-1/2 -translate-y-1/2 mr-2',
    right: 'left-full top-1/2 -translate-y-1/2 ml-2',
  };

  return (
    <span
      data-vtx-tooltip-trigger="true"
      className="relative inline-flex items-center max-w-full"
      onMouseEnter={() => setVisible(true)}
      onMouseLeave={() => setVisible(false)}
      onFocus={() => setVisible(true)}
      onBlur={() => setVisible(false)}
    >
      {children}
      {visible && (
        <span
          role="tooltip"
          className={`pointer-events-none absolute z-50 w-max max-w-[260px] p-2.5 rounded-[6px] border shadow-xl text-left vortex-view-enter ${
            posClasses[position] || posClasses.top
          }`}
          style={{
            backgroundColor: tokens.bgSurface,
            borderColor: tokens.borderStrong,
            color: tokens.textPrimary,
          }}
        >
          <span className="flex items-center justify-between gap-2">
            <span className="text-[11px] font-bold leading-tight">{content}</span>
            {badge && (
              <span
                className="px-1.5 py-0.5 rounded text-[9px] font-mono font-bold uppercase shrink-0"
                style={{
                  backgroundColor: tokens.semanticCryoBg,
                  color: tokens.semanticCryoText,
                  border: `1px solid ${tokens.semanticCryoBorder}`,
                }}
              >
                {badge}
              </span>
            )}
          </span>
          {subtext && (
            <span
              className="block text-[10px] font-mono mt-1 leading-relaxed"
              style={{ color: tokens.textSecondary }}
            >
              {subtext}
            </span>
          )}
        </span>
      )}
    </span>
  );
};

const SKIPPED_TRUNCATION_TAGS = new Set([
  'INPUT',
  'TEXTAREA',
  'SELECT',
  'OPTION',
  'SVG',
  'PATH',
  'CANVAS',
  'VIDEO',
]);

interface ActiveGlobalTooltip {
  text: string;
  subtext?: string;
  badge?: string;
  x: number;
  y: number;
  placeBelow: boolean;
}

function findTruncatedElement(
  startNode: EventTarget | null
): { element: HTMLElement; text: string; subtext?: string; badge?: string } | null {
  let current: HTMLElement | null =
    startNode instanceof HTMLElement
      ? startNode
      : startNode instanceof Node
      ? startNode.parentElement
      : null;

  for (let depth = 0; depth < 4 && current; depth++) {
    if (
      current === document.body ||
      current === document.documentElement ||
      current.hasAttribute('data-vtx-tooltip-trigger')
    ) {
      return null;
    }

    if (!SKIPPED_TRUNCATION_TAGS.has(current.tagName)) {
      const explicitTooltip = current.getAttribute('data-vtx-tooltip')?.trim();
      const subtext = current.getAttribute('data-vtx-tooltip-sub')?.trim() || undefined;
      const badge = current.getAttribute('data-vtx-tooltip-badge')?.trim() || undefined;

      if (explicitTooltip) {
        return { element: current, text: explicitTooltip, subtext, badge };
      }

      const cs = window.getComputedStyle(current);
      const isHorizontallyTruncated =
        (cs.textOverflow === 'ellipsis' ||
          cs.overflowX === 'hidden' ||
          cs.overflowX === 'clip') &&
        current.scrollWidth > current.clientWidth + 1 &&
        (cs.textOverflow === 'ellipsis' || current.childElementCount <= 2);

      const lineClamp = cs.getPropertyValue('-webkit-line-clamp');
      const isLineClamped =
        Boolean(lineClamp && lineClamp !== 'none') &&
        current.scrollHeight > current.clientHeight + 2;

      if (isHorizontallyTruncated || isLineClamped) {
        const text = (current.innerText || current.textContent || '')
          .replace(/\s+/g, ' ')
          .trim();

        if (text.length >= 3 && text.length <= 1000) {
          return { element: current, text, subtext, badge };
        }
      }
    }

    current = current.parentElement;
  }

  return null;
}

export const VortexGlobalTruncationTooltip: React.FC = () => {
  const { tokens } = useVortexTheme();
  const [tooltip, setTooltip] = useState<ActiveGlobalTooltip | null>(null);

  useEffect(() => {
    let hoverTimer: number | null = null;
    let activeEl: HTMLElement | null = null;

    const clearTimer = () => {
      if (hoverTimer !== null) {
        window.clearTimeout(hoverTimer);
        hoverTimer = null;
      }
    };

    const hideTooltip = () => {
      clearTimer();
      activeEl = null;
      setTooltip(null);
    };

    const scheduleShow = (target: EventTarget | null) => {
      const found = findTruncatedElement(target);
      if (!found) {
        if (activeEl && target instanceof Node && !activeEl.contains(target)) {
          hideTooltip();
        }
        return;
      }

      if (activeEl === found.element) return;

      clearTimer();
      activeEl = found.element;

      hoverTimer = window.setTimeout(() => {
        if (!activeEl || !document.body.contains(activeEl)) {
          hideTooltip();
          return;
        }
        const rect = activeEl.getBoundingClientRect();
        if (rect.width === 0 && rect.height === 0) {
          hideTooltip();
          return;
        }
        const placeBelow = rect.top < 64;
        const margin = 12;
        const halfEstWidth = Math.min(190, (window.innerWidth - margin * 2) / 2);
        const minCenter = margin + halfEstWidth;
        const maxCenter = Math.max(minCenter, window.innerWidth - margin - halfEstWidth);
        const clampedX = Math.min(Math.max(rect.left + rect.width / 2, minCenter), maxCenter);

        setTooltip({
          text: found.text,
          subtext: found.subtext,
          badge: found.badge,
          x: clampedX,
          y: placeBelow ? rect.bottom + 8 : rect.top - 8,
          placeBelow,
        });
      }, 120);
    };

    const handleMouseOver = (e: MouseEvent) => scheduleShow(e.target);
    const handleMouseOut = (e: MouseEvent) => {
      if (!activeEl) return;
      const related = e.relatedTarget as Node | null;
      if (!related || !activeEl.contains(related)) {
        hideTooltip();
      }
    };
    const handleFocusIn = (e: FocusEvent) => scheduleShow(e.target);
    const handleFocusOut = () => hideTooltip();
    const handleKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'Escape') hideTooltip();
    };

    document.addEventListener('mouseover', handleMouseOver);
    document.addEventListener('mouseout', handleMouseOut);
    document.addEventListener('focusin', handleFocusIn);
    document.addEventListener('focusout', handleFocusOut);
    document.addEventListener('scroll', hideTooltip, true);
    document.addEventListener('keydown', handleKeyDown);
    document.addEventListener('pointerdown', hideTooltip);

    return () => {
      clearTimer();
      document.removeEventListener('mouseover', handleMouseOver);
      document.removeEventListener('mouseout', handleMouseOut);
      document.removeEventListener('focusin', handleFocusIn);
      document.removeEventListener('focusout', handleFocusOut);
      document.removeEventListener('scroll', hideTooltip, true);
      document.removeEventListener('keydown', handleKeyDown);
      document.removeEventListener('pointerdown', hideTooltip);
    };
  }, []);

  if (!tooltip || typeof document === 'undefined') return null;

  return createPortal(
    <div
      role="tooltip"
      style={{
        position: 'fixed',
        top: `${tooltip.y}px`,
        left: `${tooltip.x}px`,
        transform: tooltip.placeBelow ? 'translate(-50%, 0)' : 'translate(-50%, -100%)',
        zIndex: 9999,
        pointerEvents: 'none',
        maxWidth: 'min(380px, calc(100vw - 24px))',
        backgroundColor: tokens.bgSurface,
        borderColor: tokens.borderStrong,
        color: tokens.textPrimary,
      }}
      className="px-3 py-2 rounded-[6px] border shadow-2xl text-left break-words"
    >
      <div className="flex items-center justify-between gap-2">
        <span className="text-[11px] font-mono font-bold leading-snug">{tooltip.text}</span>
        {tooltip.badge && (
          <span
            className="px-1.5 py-0.5 rounded text-[9px] font-mono font-bold uppercase shrink-0"
            style={{
              backgroundColor: tokens.semanticCryoBg,
              color: tokens.semanticCryoText,
              border: `1px solid ${tokens.semanticCryoBorder}`,
            }}
          >
            {tooltip.badge}
          </span>
        )}
      </div>
      {tooltip.subtext && (
        <div
          className="text-[10px] font-mono mt-1 leading-relaxed"
          style={{ color: tokens.textSecondary }}
        >
          {tooltip.subtext}
        </div>
      )}
    </div>,
    document.body
  );
};

