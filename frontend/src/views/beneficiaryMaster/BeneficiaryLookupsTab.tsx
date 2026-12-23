import React, { useState } from 'react';
import { VortexBlockShell, VortexButton, useVortexI18n } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';

interface BeneficiaryLookupsTabProps {
  tokens: any;
}

const LOOKUP_OPTIONS = [
  { key: 'pick-beneficiarios', label: 'Padrón Maestro' },
  { key: 'pick-beneficiarios-proveedores', label: 'Proveedores Comerciales' },
  { key: 'pick-beneficiarios-ejecutivos', label: 'Con Ejecutivos' },
  { key: 'pick-beneficiarios-cuentas-banco', label: 'Cuentas CLABE' },
  { key: 'pick-sucursales-beneficiario', label: 'Sucursales' },
  { key: 'pick-beneficiarios-cxp', label: 'Habilitados CXP' },
  { key: 'pick-beneficiarios-convenio', label: 'Convenios Especiales' },
  { key: 'pick-beneficiarios-adjuntos', label: 'Expediente Digital' },
];

export const BeneficiaryLookupsTab: React.FC<BeneficiaryLookupsTabProps> = ({ tokens }) => {
  const { t } = useVortexI18n();
  const [selectedLookupKey, setSelectedLookupKey] = useState('pick-beneficiarios');
  const [selectedLookupItem, setSelectedLookupItem] = useState<{ id: string | number; description: string } | null>(null);

  return (
    <VortexBlockShell
      blockId="blk-ben-lookups"
      code="MST-BEN-06"
      title="Selectores Modulares de Beneficiarios"
      subtitle={t('Catálogos emergentes y selectores modulares para órdenes de compra y facturación.')}
      tokens={tokens}
    >
      <div className="mb-4 flex flex-wrap gap-2">
        {LOOKUP_OPTIONS.map((l) => (
          <VortexButton
            key={l.key}
            variant={selectedLookupKey === l.key ? 'cryo' : 'ghost'}
            size="sm"
            onClick={() => setSelectedLookupKey(l.key)}
          >
            {l.label}
          </VortexButton>
        ))}
      </div>

      <div className="max-w-xl p-4 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg space-y-3">
        <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">
          Probar Selector ({selectedLookupKey}):
        </label>
        <LookupPicker
          lookupKey={selectedLookupKey}
          value={selectedLookupItem?.id ? String(selectedLookupItem.id) : undefined}
          onSelect={(item) => setSelectedLookupItem(item ? { id: item.id, description: item.description } : null)}
          placeholder={t('Haga clic para buscar beneficiario...')}
        />
        {selectedLookupItem && (
          <div className="p-3 bg-[var(--vtx-bgElevated)] rounded border border-[var(--vtx-borderStrong)] text-xs text-[var(--vtx-textSecondary)]">
            <span className="font-semibold text-[var(--vtx-semanticCryoText)]">Seleccionado:</span> ID {selectedLookupItem.id} &mdash; {selectedLookupItem.description}
          </div>
        )}
      </div>
    </VortexBlockShell>
  );
};
