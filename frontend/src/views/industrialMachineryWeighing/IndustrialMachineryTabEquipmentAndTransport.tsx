import React from 'react';
import {
  Plus,
  ShieldAlert,
  CheckCircle2,
  AlertCircle,
} from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import type {
  IndustrialMachineryUnitDto,
  FerryCrossingTransitRecordDto,
  SanitaryLandfillHaulageUnitDto,
} from '../../types/modular-engine';

interface IndustrialMachineryTabEquipmentAndTransportProps {
  activeTab: 'maquinaria_pesada' | 'cruces_ferri' | 'relleno_sanitario' | 'regulacion_cofepris';
  selectedCompanyId: number;
  machineryUnits: IndustrialMachineryUnitDto[];
  ferryCrossings: FerryCrossingTransitRecordDto[];
  landfillUnits: SanitaryLandfillHaulageUnitDto[];
  onOpenNewMachinery: () => void;
  onOpenNewFerry: () => void;
  onOpenNewLandfill: () => void;
  onOpenCofepris: () => void;
}

export const IndustrialMachineryTabEquipmentAndTransport: React.FC<IndustrialMachineryTabEquipmentAndTransportProps> = ({
  activeTab,
  selectedCompanyId,
  machineryUnits,
  ferryCrossings,
  landfillUnits,
  onOpenNewMachinery,
  onOpenNewFerry,
  onOpenNewLandfill,
  onOpenCofepris,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'maquinaria_pesada' && (
        <div className="space-y-6">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">Parque de Maquinaria Pesada e Industrial</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Control de horómetros acumulados, tareas operativas y tarifas por hora.</p>
            </div>
            <VortexButton variant="cryo" onClick={onOpenNewMachinery} icon={Plus}>
              Registrar Maquinaria
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
            {machineryUnits.map((m) => (
              <div key={m.id} className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-lg p-4 space-y-2">
                <div className="flex justify-between items-start">
                  <div className="font-mono text-[var(--vtx-semanticCryoText)] font-bold text-base">{m.economicNumber}</div>
                  <VortexStatusBadge status={m.status === 'DISPONIBLE' ? 'ON_TIME' : 'SLA_WARN'} labelOverride={m.status} />
                </div>
                <div className="text-sm font-semibold text-[var(--vtx-textPrimary)]">{m.brand} {m.model} ({m.modelYear})</div>
                <div className="text-xs text-[var(--vtx-textMuted)]">{m.machineryType}</div>
                <div className="flex justify-between items-center text-xs border-t border-[var(--vtx-borderStrong)] pt-2 mt-2">
                  <span className="text-[var(--vtx-textMuted)]">Horómetro:</span>
                  <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">{m.currentHourMeter.toFixed(1)} hrs</span>
                </div>
                <div className="flex justify-between items-center text-xs">
                  <span className="text-[var(--vtx-textMuted)]">Renta / hr:</span>
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">${m.hourlyRentalRate.toFixed(2)}</span>
                </div>
              </div>
            ))}
          </div>

          <VortexBlockShell title={t('Catálogo y Trazabilidad de Maquinaria')}>
            <DynamicBrowserGrid browserKey="unidades-maquinaria-grid" companyId={selectedCompanyId} />
          </VortexBlockShell>

          <VortexBlockShell title={t('Bitácora de Tareas y Horas Operadas')}>
            <DynamicBrowserGrid browserKey="tareas-maquinaria-grid" companyId={selectedCompanyId} />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'cruces_ferri' && (
        <div className="space-y-6">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">Logística Marítima y Cruces de Ferri</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Reservaciones, control de transbordadores y tarifas marítimas.</p>
            </div>
            <VortexButton variant="cryo" onClick={onOpenNewFerry} icon={Plus}>
              Reservar Cruce Ferri
            </VortexButton>
          </div>

          <VortexBlockShell title={t('Cruces Programados y Confirmados')}>
            <VortexDataTable
              data={ferryCrossings}
              emptyMessage="No hay cruces de ferri registrados."
              columns={[
                {
                  key: 'crossingFolio',
                  header: 'Folio',
                  render: (f) => <span className="font-mono font-medium text-[var(--vtx-semanticCryoText)]">{f.crossingFolio}</span>,
                },
                {
                  key: 'shippingLine',
                  header: 'Naviera & Embarcación',
                  render: (f) => (
                    <div>
                      <div className="font-semibold text-[var(--vtx-textPrimary)]">{f.ferryShippingLine}</div>
                      <div className="text-xs text-[var(--vtx-textMuted)]">{f.vesselName}</div>
                    </div>
                  ),
                },
                {
                  key: 'routePath',
                  header: 'Ruta',
                  render: (f) => <span className="text-[var(--vtx-textSecondary)]">{f.routePath}</span>,
                },
                {
                  key: 'plates',
                  header: 'Tractor / Remolque',
                  render: (f) => <span className="font-mono text-[var(--vtx-textPrimary)]">{f.tractorPlates} {f.trailerPlates ? `/ ${f.trailerPlates}` : ''}</span>,
                },
                {
                  key: 'bookingCode',
                  header: 'Cód. Reservación',
                  render: (f) => <span className="font-mono text-[var(--vtx-semanticWarnText)] font-bold">{f.bookingConfirmationCode}</span>,
                },
                {
                  key: 'fare',
                  header: 'Tarifa Cruce',
                  align: 'right',
                  render: (f) => <span className="font-bold text-[var(--vtx-textPrimary)]">${f.crossingFareAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
                },
                {
                  key: 'status',
                  header: 'Estatus',
                  align: 'center',
                  render: (f) => <VortexStatusBadge status={f.status === 'RESERVADO' ? 'ON_TIME' : 'SETTLED_EPOD'} labelOverride={f.status} />,
                },
              ]}
            />
          </VortexBlockShell>

          <VortexBlockShell title={t('Navegador Dinámico de Ferri')}>
            <DynamicBrowserGrid browserKey="master-pick-ferri-grid" companyId={selectedCompanyId} />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'relleno_sanitario' && (
        <div className="space-y-6">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">Padrón de Unidades de Relleno Sanitario</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Permisos ambientales SEMARNAT, cubicaje autorizado y lona protectora.</p>
            </div>
            <VortexButton variant="cryo" onClick={onOpenNewLandfill} icon={Plus}>
              Registrar Unidad Ambiental
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {landfillUnits.map((u) => (
              <div key={u.id} className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-lg p-4 space-y-2">
                <div className="flex justify-between items-start">
                  <div className="font-mono text-[var(--vtx-semanticCryoText)] font-bold text-base">{u.economicNumber} ({u.vehiclePlates})</div>
                  <VortexStatusBadge status={u.status === 'VIGENTE' ? 'ON_TIME' : 'CUSTOMS_HOLD'} labelOverride={u.status} />
                </div>
                <div className="text-xs text-[var(--vtx-textSecondary)] font-medium">Permiso: {u.environmentalPermitNumber}</div>
                <div className="text-xs text-[var(--vtx-textMuted)]">{t('Destino:')} {u.landfillFacilityName}</div>
                <div className="grid grid-cols-2 gap-2 text-xs border-t border-[var(--vtx-borderStrong)] pt-2 mt-2">
                  <div>
                    <span className="text-[var(--vtx-textMuted)]">Capacidad:</span>
                    <span className="text-[var(--vtx-semanticOkText)] ml-1 font-semibold">{u.authorizedVolumeCapacityM3} m³</span>
                  </div>
                  <div className="text-right">
                    <span className="text-[var(--vtx-textMuted)]">Carga Máx:</span>
                    <span className="text-[var(--vtx-textSecondary)] ml-1 font-semibold">{u.maxGrossPayloadTons} Ton</span>
                  </div>
                </div>
              </div>
            ))}
          </div>

          <VortexBlockShell title={t('Grid de Control Ambiental')}>
            <DynamicBrowserGrid browserKey="unidades-relleno-sanitario-grid" companyId={selectedCompanyId} />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'regulacion_cofepris' && (
        <div className="space-y-6">
          <div className="flex justify-between items-center">
            <div>
              <h2 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">Regulación Sanitaria COFEPRIS y Pipas Químicas / Grado Alimenticio</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">Certificados de lavado CIP, monitoreo de cadena de frío y registros sanitarios.</p>
            </div>
            <VortexButton variant="cryo" onClick={onOpenCofepris} icon={ShieldAlert}>
              Auditar Perfil COFEPRIS
            </VortexButton>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <VortexBlockShell title="Requisitos Sanitarios Mandatorios COFEPRIS">
              <div className="space-y-3 text-sm text-[var(--vtx-textSecondary)]">
                <div className="flex items-start gap-3 p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)]">
                  <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticOkText)] mt-0.5" />
                  <div>
                    <span className="font-semibold text-[var(--vtx-textPrimary)]">Cadena de Frío Activa:</span>
                    <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">Sensores telemáticos con lectura de temperatura cada 5 minutos.</p>
                  </div>
                </div>
                <div className="flex items-start gap-3 p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)]">
                  <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticOkText)] mt-0.5" />
                  <div>
                    <span className="font-semibold text-[var(--vtx-textPrimary)]">Dictamen y Registro VUCEM:</span>
                    <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">Cotejo automático de fracción arancelaria y número CAS químico.</p>
                  </div>
                </div>
                <div className="flex items-start gap-3 p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderStrong)]">
                  <AlertCircle className="w-5 h-5 text-[var(--vtx-semanticCryoText)] mt-0.5" />
                  <div>
                    <span className="font-semibold text-[var(--vtx-textPrimary)]">Certificado de Lavado CIP en Pipas:</span>
                    <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">Vigencia máxima de 72 horas para transporte grado alimenticio.</p>
                  </div>
                </div>
              </div>
            </VortexBlockShell>

            <VortexBlockShell title="Tipos de Operación y Beneficiarios">
              <DynamicBrowserGrid browserKey="tipos-operacion-beneficiario-grid" companyId={selectedCompanyId} />
            </VortexBlockShell>
          </div>
        </div>
      )}
    </>
  );
};
