import { describe, expect, it } from 'vitest';
import { parseCsv, parseCsvRecords } from '../utils/csv';

describe('csv parser', () => {
  it('parses quoted values, commas and line breaks', () => {
    const rows = parseCsv('\uFEFFname,notes\r\n"Pérez, Juan","línea 1\nlínea 2"\r\n');
    expect(rows).toEqual([
      ['name', 'notes'],
      ['Pérez, Juan', 'línea 1\nlínea 2'],
    ]);
  });

  it('maps header records and skips empty rows', () => {
    const records = parseCsvRecords('code,amount\nA-1,150.5\n\nB-2,200\n');
    expect(records).toEqual([
      { code: 'A-1', amount: '150.5' },
      { code: 'B-2', amount: '200' },
    ]);
  });

  it('returns an empty list for empty input', () => {
    expect(parseCsvRecords('')).toEqual([]);
  });
});
