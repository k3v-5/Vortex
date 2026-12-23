import React, { useState } from 'react';
import { VortexBlockShell, VortexButton, useVortexI18n } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../../components/modular/LookupPicker';

interface PodDocumentControlBrowsersAndPickersTabProps {
  companyId: number;
}

export const PodDocumentControlBrowsersAndPickersTab: React.FC<PodDocumentControlBrowsersAndPickersTabProps> = ({
  companyId,
}) => {
  const { t } = useVortexI18n();
  const [selectedBrowserKey, setSelectedBrowserKey] = useState('brw-documentos-adjuntos');
  const [selectedLookupKey, setSelectedLookupKey] = useState('pick-documentos-viaje');

  const browserOptions = [
    { key: 'brw-documentos-adjuntos', label: 'Expedientes Digitales' },
    { key: 'brw-reporte-adjuntos-de-entregas', label: 'Auditoría Soportes POD' },
    { key: 'brw-reporte-evidencias-cliente', label: 'Evidencias por Cliente' },
  ];

  const lookupOptions = [
    { key: 'pick-documentos-viaje', label: 'Docs de Viaje' },
    { key: 'pick-documentos-orden', label: 'Docs por Orden' },
    { key: 'pick-orden-adjuntos', label: 'Adjuntos de Orden' },
    { key: 'pick-soporte-entrega-adjuntos', label: 'Soportes Entrega POD' },
    { key: 'pick-soporte-entrega-adjuntos-historico', label: 'Histórico Soportes' },
    { key: 'pick-evidencias-convenio', label: 'Evidencias Convenio' },
    { key: 'pick-evidencias-proveedor', label: 'Evidencias Proveedor' },
    { key: 'pick-tipo-adjuntos', label: 'Tipos de Adjunto' },
    { key: 'pick-tipo-documentos-adjuntos', label: 'Tipos Docs Facturación' },
  ];

  return (
    <div className="space-y-6">
      <VortexBlockShell
        title={t('Explorador Universal de Evidencias')}
        subtitle={t('Consultas interactivas con filtros avanzados y exportación nativa a Excel')}
      >
        <div className="flex flex-wrap gap-2 mb-4">
          {browserOptions.map((b) => (
            <VortexButton
              key={b.key}
              variant={selectedBrowserKey === b.key ? 'primary' : 'secondary'}
              size="sm"
              onClick={() => setSelectedBrowserKey(b.key)}
            >
              {b.label}
            </VortexButton>
          ))}
        </div>
        <DynamicBrowserGrid browserKey={selectedBrowserKey} companyId={companyId} />
      </VortexBlockShell>

      <VortexBlockShell
        title={t('Banco de Selectores Canónicos (Lookups)')}
        subtitle="Validación de componentes modulares y catálogos universales"
      >
        <div className="flex flex-wrap gap-2 mb-4">
          {lookupOptions.map((l) => (
            <VortexButton
              key={l.key}
              variant={selectedLookupKey === l.key ? 'primary' : 'secondary'}
              size="sm"
              onClick={() => setSelectedLookupKey(l.key)}
            >
              {l.label}
            </VortexButton>
          ))}
        </div>
        <div className="max-w-md">
          <LookupPicker
            lookupKey={selectedLookupKey}
            companyId={companyId}
            label={`Selector Activo: ${selectedLookupKey}`}
            placeholder={t('Buscar registro...')}
            onSelect={() => {}}
          />
        </div>
      </VortexBlockShell>
    </div>
  );
};
