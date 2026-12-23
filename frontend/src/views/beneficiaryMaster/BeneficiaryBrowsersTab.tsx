import React, { useState } from 'react';
import { VortexBlockShell, VortexButton, useVortexI18n } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';

interface BeneficiaryBrowsersTabProps {
  tokens: any;
  selectedCompanyId: number;
}

const BROWSER_OPTIONS = [
  { key: 'brw-padron-beneficiarios', label: 'Padrón Maestro CXP' },
  { key: 'brw-cuentas-bancarias-beneficiario', label: 'Cuentas Bancarias CLABE' },
  { key: 'brw-beneficiario-adjuntos', label: 'Expediente Digital' },
  { key: 'brw-configuracion-beneficiario-cfdi', label: 'Parámetros Fiscales CFDI' },
  { key: 'brw-contactos-beneficiario', label: 'Directorio de Contactos' },
  { key: 'brw-sucursales-beneficiario', label: 'Sucursales Operativas' },
];

export const BeneficiaryBrowsersTab: React.FC<BeneficiaryBrowsersTabProps> = ({
  tokens,
  selectedCompanyId,
}) => {
  const { t } = useVortexI18n();
  const [selectedBrowserKey, setSelectedBrowserKey] = useState('brw-padron-beneficiarios');

  return (
    <VortexBlockShell
      blockId="blk-ben-browsers"
      code="MST-BEN-05"
      title={t('Navegador Universal de Consultas de Beneficiarios')}
      subtitle={t('Navegación tabular avanzada con filtros multidimensionales y exportación a Excel.')}
      tokens={tokens}
    >
      <div className="mb-4 flex flex-wrap gap-2">
        {BROWSER_OPTIONS.map((b) => (
          <VortexButton
            key={b.key}
            variant={selectedBrowserKey === b.key ? 'primary' : 'ghost'}
            size="sm"
            onClick={() => setSelectedBrowserKey(b.key)}
          >
            {b.label}
          </VortexButton>
        ))}
      </div>
      <DynamicBrowserGrid browserKey={selectedBrowserKey} companyId={selectedCompanyId} />
    </VortexBlockShell>
  );
};
