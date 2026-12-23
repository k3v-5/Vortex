import { ES_BASE_DICT as ES_CORE_BASE_DICT } from './esBaseDictionary';
import { EN_BASE_DICT as EN_CORE_BASE_DICT } from './enBaseDictionary';
import { ES_EXTENDED_DICT } from './esExtendedDictionary';
import { EN_EXTENDED_DICT } from './enExtendedDictionary';

export const ES_BASE_DICT: Record<string, string> = {
  ...ES_CORE_BASE_DICT,
  ...ES_EXTENDED_DICT,
};

export const EN_BASE_DICT: Record<string, string> = {
  ...EN_CORE_BASE_DICT,
  ...EN_EXTENDED_DICT,
};
