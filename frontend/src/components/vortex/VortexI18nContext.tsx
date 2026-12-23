import React, { createContext, useContext, useState, useEffect, useMemo, ReactNode, useRef } from 'react';
import { Globe } from 'lucide-react';
import { VortexThemeTokens } from './vortex-tokens';
import { VortexButton } from './core/VortexButton';
import { ES_BASE_DICT, EN_BASE_DICT } from '../../i18n/baseDictionaries';
import { ES_NAV_DICT, EN_NAV_DICT } from '../../i18n/navDictionaries';
import {
  VortexLanguage,
  ES_PHRASE_DICTIONARY,
  EN_PHRASE_DICTIONARY,
  FULL_EN_TO_ES_DICT,
  translateText,
} from '../../i18n/phraseDictionaries';

export type { VortexLanguage };
export {
  ES_BASE_DICT,
  EN_BASE_DICT,
  ES_NAV_DICT,
  EN_NAV_DICT,
  ES_PHRASE_DICTIONARY,
  EN_PHRASE_DICTIONARY,
  FULL_EN_TO_ES_DICT,
  translateText,
};

export interface VortexI18nContextValue {
  language: VortexLanguage;
  setLanguage: (lang: VortexLanguage) => void;
  toggleLanguage: () => void;
  t: (key: string, fallback?: string, params?: Record<string, string | number>) => string;
  isSpanish: boolean;
  isEnglish: boolean;
}


const VortexI18nContext = createContext<VortexI18nContextValue | undefined>(undefined);

export const VortexI18nProvider: React.FC<{
  children: ReactNode;
  defaultLanguage?: VortexLanguage;
}> = ({ children, defaultLanguage = 'es' }) => {
  const [language, setLanguageState] = useState<VortexLanguage>(() => {
    if (typeof window !== 'undefined') {
      const saved = localStorage.getItem('vortex_language');
      if (saved === 'es' || saved === 'en') return saved;
      localStorage.setItem('vortex_language', defaultLanguage);
      return defaultLanguage;
    }
    return defaultLanguage;
  });

  const languageRef = useRef<VortexLanguage>(language);
  const observerRef = useRef<MutationObserver | null>(null);
  languageRef.current = language;

  const setLanguage = (lang: VortexLanguage) => {
    // Synchronously update ref and pause observer BEFORE React commits translated t() text nodes,
    // preventing the outgoing language observer from overwriting React's incoming translations.
    languageRef.current = lang;
    observerRef.current?.disconnect();
    setLanguageState(lang);
    if (typeof window !== 'undefined') {
      localStorage.setItem('vortex_language', lang);
      document.documentElement.lang = lang;
      document.title = lang === 'en' ? 'Vortex - Cloud ERP Platform' : 'Vortex - Plataforma ERP Cloud';
    }
  };

  const toggleLanguage = () => {
    setLanguage(language === 'es' ? 'en' : 'es');
  };

  const activeDict = useMemo(() => {
    const base = language === 'en' ? EN_BASE_DICT : ES_BASE_DICT;
    const nav = language === 'en' ? EN_NAV_DICT : ES_NAV_DICT;
    const combined: Record<string, string> = { ...base };
    Object.entries(nav).forEach(([k, v]) => {
      combined[`nav.${k}`] = v;
    });
    return combined;
  }, [language]);

  const t = useMemo(() => {
    return (key: string, fallback?: string, params?: Record<string, string | number>): string => {
      let val = activeDict[key];
      if (!val) {
        val = translateText(fallback !== undefined ? fallback : key, language);
      }
      if (params) {
        Object.entries(params).forEach(([pKey, pVal]) => {
          val = val.replace(new RegExp(`\\{${pKey}\\}`, 'g'), String(pVal));
        });
      }
      return val;
    };
  }, [activeDict, language]);

  // DOM Reactive Auto-Translator for Screen Text Nodes and Form Placeholders
  // Tracks last auto-applied value so React updates (via t() or state) are never overwritten by stale cached text.
  const nodeMapRef = useRef<WeakMap<Node, string>>(new WeakMap());
  const lastAppliedMapRef = useRef<WeakMap<Node, string>>(new WeakMap());
  const isTranslatingRef = useRef(false);

  useEffect(() => {
    if (typeof window === 'undefined' || typeof document === 'undefined') return;

    const nodeMap = nodeMapRef.current;
    const lastAppliedMap = lastAppliedMapRef.current;
    document.documentElement.lang = language;
    document.title = language === 'en' ? 'Vortex - Cloud ERP Platform' : 'Vortex - Plataforma ERP Cloud';

    const translateTextNode = (currentNode: Node) => {
      const currentVal = currentNode.nodeValue || '';
      const lastApplied = lastAppliedMap.get(currentNode);

      // Only reuse the cached original when the DOM still contains the exact string WE auto-translated last.
      // Whenever React updates a text node (e.g. via t() or state), adopt React's text as the source of truth.
      const sourceText =
        lastApplied !== undefined && currentVal === lastApplied
          ? nodeMap.get(currentNode) ?? currentVal
          : currentVal;
      nodeMap.set(currentNode, sourceText);

      if (language === 'es' && lastApplied === undefined) {
        return;
      }

      const translated = translateText(sourceText, language);
      if (translated !== currentVal) {
        currentNode.nodeValue = translated;
        lastAppliedMap.set(currentNode, translated);
      } else if (lastApplied !== undefined && sourceText !== currentVal) {
        currentNode.nodeValue = sourceText;
        lastAppliedMap.set(currentNode, sourceText);
      } else if (translated === currentVal && sourceText === currentVal) {
        lastAppliedMap.delete(currentNode);
      }
    };

    const translateDom = (root: Node = document.body) => {
      if (isTranslatingRef.current) return;
      isTranslatingRef.current = true;

      try {
        if (root.nodeType === Node.TEXT_NODE) {
          const parent = root.parentElement;
          const tag = parent?.tagName.toLowerCase();
          if (parent && tag !== 'script' && tag !== 'style' && tag !== 'code' && tag !== 'pre') {
            const text = root.nodeValue?.trim();
            if (text && text.length >= 2) {
              translateTextNode(root);
            }
          }
          return;
        }

        const walker = document.createTreeWalker(
          root,
          NodeFilter.SHOW_TEXT,
          {
            acceptNode: (node) => {
              const parent = node.parentElement;
              if (!parent) return NodeFilter.FILTER_REJECT;
              const tag = parent.tagName.toLowerCase();
              if (tag === 'script' || tag === 'style' || tag === 'code' || tag === 'pre') {
                return NodeFilter.FILTER_REJECT;
              }
              const text = node.nodeValue?.trim();
              if (!text || text.length < 2) return NodeFilter.FILTER_SKIP;
              return NodeFilter.FILTER_ACCEPT;
            },
          }
        );

        let currentNode = walker.nextNode();
        while (currentNode) {
          translateTextNode(currentNode);
          currentNode = walker.nextNode();
        }

        const syncAttribute = (el: Element, attrName: string) => {
          const curr = el.getAttribute(attrName);
          if (!curr) return;
          const origAttr = `data-vtx-orig-${attrName}`;
          const lastAttr = `data-vtx-last-${attrName}`;
          const lastVal = el.getAttribute(lastAttr);
          const orig =
            lastVal !== null && curr === lastVal
              ? el.getAttribute(origAttr) || curr
              : curr;
          el.setAttribute(origAttr, orig);
          if (language === 'es' && lastVal === null) return;
          const nextVal = translateText(orig, language);
          if (nextVal !== curr) {
            el.setAttribute(attrName, nextVal);
            el.setAttribute(lastAttr, nextVal);
          } else if (nextVal === orig) {
            el.removeAttribute(lastAttr);
          }
        };

        const TRANSLATABLE_ATTRS = [
          'title',
          'aria-label',
          'data-vtx-tooltip',
          'data-vtx-tooltip-sub',
          'data-vtx-tooltip-badge',
        ] as const;

        const rootElement = root instanceof Element ? root : document.body;

        // Translate Placeholders without overwriting dynamic React updates
        const inputs = rootElement.matches?.('input, textarea')
          ? [rootElement, ...Array.from(rootElement.querySelectorAll('input, textarea'))]
          : Array.from(rootElement.querySelectorAll('input, textarea'));
        inputs.forEach((el) => {
          const inputEl = el as HTMLInputElement | HTMLTextAreaElement;
          if (!inputEl.placeholder) return;
          const lastPh = inputEl.getAttribute('data-vtx-last-placeholder');
          const orig =
            lastPh !== null && inputEl.placeholder === lastPh
              ? inputEl.getAttribute('data-vtx-orig-placeholder') || inputEl.placeholder
              : inputEl.placeholder;
          inputEl.setAttribute('data-vtx-orig-placeholder', orig);
          if (language === 'es' && lastPh === null) return;
          const nextPh = translateText(orig, language);
          if (nextPh !== inputEl.placeholder) {
            inputEl.placeholder = nextPh;
            inputEl.setAttribute('data-vtx-last-placeholder', nextPh);
          } else if (nextPh === orig) {
            inputEl.removeAttribute('data-vtx-last-placeholder');
          }
        });

        // Translate tooltip, title and aria-label attributes preserving data-vtx-orig-*
        const attrSelector = TRANSLATABLE_ATTRS.map((a) => `[${a}]`).join(', ');
        const attrElements = rootElement.matches?.(attrSelector)
          ? [rootElement, ...Array.from(rootElement.querySelectorAll(attrSelector))]
          : Array.from(rootElement.querySelectorAll(attrSelector));
        attrElements.forEach((el) => {
          TRANSLATABLE_ATTRS.forEach((attrName) => {
            if (el.hasAttribute(attrName)) {
              syncAttribute(el, attrName);
            }
          });
        });
      } finally {
        isTranslatingRef.current = false;
      }
    };

    // Run initial pass
    translateDom();

    // Attach MutationObserver for dynamic React DOM mutations
    const effectLang = language;
    const observer = new MutationObserver((mutations) => {
      if (isTranslatingRef.current || languageRef.current !== effectLang) return;
      for (const m of mutations) {
        if (m.type === 'childList') {
          m.addedNodes.forEach((node) => translateDom(node));
        } else if (m.type === 'characterData' && m.target) {
          const curr = m.target.nodeValue || '';
          const last = lastAppliedMap.get(m.target);
          if (curr !== last) {
            nodeMap.set(m.target, curr);
            lastAppliedMap.delete(m.target);
            translateDom(m.target);
          }
        } else if (m.type === 'attributes' && m.target instanceof Element) {
          translateDom(m.target);
        }
      }
    });

    observerRef.current = observer;
    observer.observe(document.body, {
      childList: true,
      subtree: true,
      characterData: true,
      attributes: true,
      attributeFilter: [
        'placeholder',
        'title',
        'aria-label',
        'data-vtx-tooltip',
        'data-vtx-tooltip-sub',
        'data-vtx-tooltip-badge',
      ],
    });

    return () => {
      observer.disconnect();
      if (observerRef.current === observer) {
        observerRef.current = null;
      }
    };
  }, [language]);

  const value = useMemo(
    () => ({
      language,
      setLanguage,
      toggleLanguage,
      t,
      isSpanish: language === 'es',
      isEnglish: language === 'en',
    }),
    [language, t]
  );

  return <VortexI18nContext.Provider value={value}>{children}</VortexI18nContext.Provider>;
};

const DEFAULT_I18N_VALUE: VortexI18nContextValue = {
  language: 'es',
  setLanguage: () => {},
  toggleLanguage: () => {},
  t: (key: string, fallback?: string, params?: Record<string, string | number>) => {
    let val = ES_BASE_DICT[key] || translateText(fallback ?? key, 'es');
    if (params) {
      Object.entries(params).forEach(([pKey, pVal]) => {
        val = val.replace(new RegExp(`\\{${pKey}\\}`, 'g'), String(pVal));
      });
    }
    return val;
  },
  isSpanish: true,
  isEnglish: false,
};

export const useVortexI18n = (): VortexI18nContextValue => {
  const context = useContext(VortexI18nContext);
  return context || DEFAULT_I18N_VALUE;
};

export interface VortexLanguageSelectorProps {
  tokens?: VortexThemeTokens;
  className?: string;
}

export const VortexLanguageSelector: React.FC<VortexLanguageSelectorProps> = ({
  tokens,
  className = '',
}) => {
  const { language, setLanguage } = useVortexI18n();

  const isEs = language === 'es';

  return (
    <div
      className={`inline-flex items-center gap-0.5 rounded-[6px] border p-0.5 text-xs font-mono font-bold select-none ${className}`}
      style={{
        backgroundColor: tokens?.bgElevated || 'var(--vtx-bgElevated)',
        borderColor: tokens?.borderDefault || 'var(--vtx-borderDefault)',
      }}
      title={isEs ? 'Idioma activo: Español · Clic para cambiar a Inglés' : 'Active language: English · Click to switch to Spanish'}
    >
      <div className="flex items-center gap-1 px-1.5 py-0.5 opacity-70">
        <Globe className="w-3.5 h-3.5" style={{ color: tokens?.accentPrimary || 'var(--vtx-accentPrimary)' }} />
      </div>

      <VortexButton
        variant={isEs ? 'primary' : 'ghost'}
        size="xs"
        onClick={() => setLanguage('es')}
        tokens={tokens}
        className={`!min-h-[22px] !px-2 !py-0.5 !border-transparent ${isEs ? 'shadow-sm font-extrabold' : 'opacity-70 hover:opacity-100'}`}
      >
        ES
      </VortexButton>

      <VortexButton
        variant={!isEs ? 'primary' : 'ghost'}
        size="xs"
        onClick={() => setLanguage('en')}
        tokens={tokens}
        className={`!min-h-[22px] !px-2 !py-0.5 !border-transparent ${!isEs ? 'shadow-sm font-extrabold' : 'opacity-70 hover:opacity-100'}`}
      >
        EN
      </VortexButton>
    </div>
  );
};

