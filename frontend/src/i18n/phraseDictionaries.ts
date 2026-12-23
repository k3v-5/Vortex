import { ES_PHRASE_DICTIONARY_PART1 } from './esPhraseDictionaryPart1';
import { ES_PHRASE_DICTIONARY_PART2 } from './esPhraseDictionaryPart2';
import { ES_PHRASE_DICTIONARY_PART3 } from './esPhraseDictionaryPart3';
import { ES_PHRASE_DICTIONARY_PART4 } from './esPhraseDictionaryPart4';
import { ES_PHRASE_DICTIONARY_PART5 } from './esPhraseDictionaryPart5';
import { ES_PHRASE_DICTIONARY_PART6 } from './esPhraseDictionaryPart6';
import { ES_PHRASE_DICTIONARY_PART7 } from './esPhraseDictionaryPart7';
import { ES_PHRASE_DICTIONARY_PART8 } from './esPhraseDictionaryPart8';
import { ES_PHRASE_DICTIONARY_PART9 } from './esPhraseDictionaryPart9';
import { ES_PHRASE_DICTIONARY_PART10 } from './esPhraseDictionaryPart10';
import { ES_PHRASE_DICTIONARY_PART11 } from './esPhraseDictionaryPart11';
import { ES_PHRASE_DICTIONARY_PART12 } from './esPhraseDictionaryPart12';
import { ES_PHRASE_DICTIONARY_PART13 } from './esPhraseDictionaryPart13';
import { ES_PHRASE_DICTIONARY_PART14 } from './esPhraseDictionaryPart14';
import { EN_PHRASE_DICTIONARY_PART1 } from './enPhraseDictionaryPart1';
import { EN_PHRASE_DICTIONARY_PART2 } from './enPhraseDictionaryPart2';
import { EN_PHRASE_DICTIONARY_PART3 } from './enPhraseDictionaryPart3';
import { EN_PHRASE_DICTIONARY_PART4 } from './enPhraseDictionaryPart4';
import { EN_PHRASE_DICTIONARY_PART5 } from './enPhraseDictionaryPart5';
import { EN_PHRASE_DICTIONARY_PART6 } from './enPhraseDictionaryPart6';
import { EN_PHRASE_DICTIONARY_PART7 } from './enPhraseDictionaryPart7';
import { EN_PHRASE_DICTIONARY_PART8 } from './enPhraseDictionaryPart8';
import { EN_PHRASE_DICTIONARY_PART9 } from './enPhraseDictionaryPart9';
import { EN_PHRASE_DICTIONARY_PART10 } from './enPhraseDictionaryPart10';
import { EN_PHRASE_DICTIONARY_PART11 } from './enPhraseDictionaryPart11';
import { EN_PHRASE_DICTIONARY_PART12 } from './enPhraseDictionaryPart12';
import { EN_PHRASE_DICTIONARY_PART13 } from './enPhraseDictionaryPart13';
import { EN_PHRASE_DICTIONARY_PART14 } from './enPhraseDictionaryPart14';
import { ES_NAV_DICT, EN_NAV_DICT } from './navDictionaries';

export type VortexLanguage = 'es' | 'en';

export const ES_PHRASE_DICTIONARY: Record<string, string> = {
  ...ES_PHRASE_DICTIONARY_PART1,
  ...ES_PHRASE_DICTIONARY_PART2,
  ...ES_PHRASE_DICTIONARY_PART3,
  ...ES_PHRASE_DICTIONARY_PART4,
  ...ES_PHRASE_DICTIONARY_PART5,
  ...ES_PHRASE_DICTIONARY_PART6,
  ...ES_PHRASE_DICTIONARY_PART7,
  ...ES_PHRASE_DICTIONARY_PART8,
  ...ES_PHRASE_DICTIONARY_PART9,
  ...ES_PHRASE_DICTIONARY_PART10,
  ...ES_PHRASE_DICTIONARY_PART11,
  ...ES_PHRASE_DICTIONARY_PART12,
  ...ES_PHRASE_DICTIONARY_PART13,
  ...ES_PHRASE_DICTIONARY_PART14,
};

export const EN_PHRASE_DICTIONARY: Record<string, string> = {
  ...EN_PHRASE_DICTIONARY_PART1,
  ...EN_PHRASE_DICTIONARY_PART2,
  ...EN_PHRASE_DICTIONARY_PART3,
  ...EN_PHRASE_DICTIONARY_PART4,
  ...EN_PHRASE_DICTIONARY_PART5,
  ...EN_PHRASE_DICTIONARY_PART6,
  ...EN_PHRASE_DICTIONARY_PART7,
  ...EN_PHRASE_DICTIONARY_PART8,
  ...EN_PHRASE_DICTIONARY_PART9,
  ...EN_PHRASE_DICTIONARY_PART10,
  ...EN_PHRASE_DICTIONARY_PART11,
  ...EN_PHRASE_DICTIONARY_PART12,
  ...EN_PHRASE_DICTIONARY_PART13,
  ...EN_PHRASE_DICTIONARY_PART14,
};

export const FULL_EN_TO_ES_DICT: Record<string, string> = { ...EN_PHRASE_DICTIONARY };
for (const [esKey, enVal] of Object.entries(ES_PHRASE_DICTIONARY)) {
  if (enVal && !FULL_EN_TO_ES_DICT[enVal]) {
    FULL_EN_TO_ES_DICT[enVal] = esKey;
  }
}
for (const [navSlug, enTitle] of Object.entries(EN_NAV_DICT)) {
  const esTitle = ES_NAV_DICT[navSlug];
  if (esTitle && !FULL_EN_TO_ES_DICT[enTitle]) {
    FULL_EN_TO_ES_DICT[enTitle] = esTitle;
  }
}

const ES_PHRASE_LOWER_DICT: Record<string, string> = {};
for (const [esKey, enVal] of Object.entries(ES_PHRASE_DICTIONARY)) {
  ES_PHRASE_LOWER_DICT[esKey.toLowerCase()] = enVal;
}

const FULL_EN_TO_ES_LOWER_DICT: Record<string, string> = {};
for (const [enKey, esVal] of Object.entries(FULL_EN_TO_ES_DICT)) {
  FULL_EN_TO_ES_LOWER_DICT[enKey.toLowerCase()] = esVal;
}

export function translateText(text: string, targetLang: VortexLanguage): string {
  if (!text || typeof text !== 'string') return text;
  const trimmed = text.trim();
  if (!trimmed || trimmed.length < 2) return text;

  if (targetLang === 'en') {
    if (ES_PHRASE_DICTIONARY[trimmed]) {
      return text.replace(trimmed, ES_PHRASE_DICTIONARY[trimmed]);
    }
    if (trimmed.endsWith(':') && ES_PHRASE_DICTIONARY[trimmed.slice(0, -1)]) {
      return text.replace(trimmed, `${ES_PHRASE_DICTIONARY[trimmed.slice(0, -1)]}:`);
    }
    const lower = trimmed.toLowerCase();
    if (ES_PHRASE_LOWER_DICT[lower]) {
      return text.replace(trimmed, ES_PHRASE_LOWER_DICT[lower]);
    }
    if (lower.endsWith(':') && ES_PHRASE_LOWER_DICT[lower.slice(0, -1)]) {
      return text.replace(trimmed, `${ES_PHRASE_LOWER_DICT[lower.slice(0, -1)]}:`);
    }
  } else {
    if (FULL_EN_TO_ES_DICT[trimmed]) {
      return text.replace(trimmed, FULL_EN_TO_ES_DICT[trimmed]);
    }
    if (trimmed.endsWith(':') && FULL_EN_TO_ES_DICT[trimmed.slice(0, -1)]) {
      return text.replace(trimmed, `${FULL_EN_TO_ES_DICT[trimmed.slice(0, -1)]}:`);
    }
    const lower = trimmed.toLowerCase();
    if (FULL_EN_TO_ES_LOWER_DICT[lower]) {
      return text.replace(trimmed, FULL_EN_TO_ES_LOWER_DICT[lower]);
    }
    if (lower.endsWith(':') && FULL_EN_TO_ES_LOWER_DICT[lower.slice(0, -1)]) {
      return text.replace(trimmed, `${FULL_EN_TO_ES_LOWER_DICT[lower.slice(0, -1)]}:`);
    }
  }
  return text;
}
