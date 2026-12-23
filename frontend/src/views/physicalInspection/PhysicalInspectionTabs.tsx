import React from 'react';
import {
  Shield,
  ClipboardCheck,
  AlertOctagon,
  Truck,
  Gauge,
  Search,
  Plus,
  CheckCircle,
  AlertTriangle,
  Wrench,
  Activity,
  Check,
} from 'lucide-react';
import {
  useVortexTheme,
  VortexTabs,
  VortexInput,
  VortexButton,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import {
  Nom068PhysicalInspectionDto,
  PreTripInspectionRecordDto,
} from '../../types/modular-engine';
import { PhysicalInspectionState, PhysicalInspectionTab } from './usePhysicalInspectionState';
import { getInspectionColumns, getPreTripColumns } from './physicalInspectionColumns';

interface PhysicalInspectionTabsProps {
  state: PhysicalInspectionState;
  onVerifyTirePressure: (e: React.FormEvent) => void;
}

export const PhysicalInspectionTabs: React.FC<PhysicalInspectionTabsProps> = ({
  state,
  onVerifyTirePressure,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const {
    activeTab,
    setActiveTab,
    searchTerm,
    setSearchTerm,
    inspections,
    preTrips,
    setShowNewInspectionModal,
    setShowNewPreTripModal,
    setSelectedInspectionDetail,
    tireUnitId,
    setTireUnitId,
    tireUnit,
    setTireUnit,
    tirePos,
    setTirePos,
    tireMeasured,
    setTireMeasured,
    tireStandard,
    setTireStandard,
    tireResult,
    tireVerifying,
  } = state;

  const inspectionColumns = getInspectionColumns({
    tokens,
    onSelectDetail: (insp) => setSelectedInspectionDetail(insp),
  });

  const preTripColumns = getPreTripColumns({ tokens });

  const systems54 = [
    { cat: 'Frenos de Aire', pts: 'Puntos 1 al 12', desc: 'Espesor balatas, tambores, cámaras de servicio, fugas neumáticas', icon: AlertOctagon, color: 'text-[var(--vtx-semanticCritText)]' },
    { cat: 'Dirección y Terminales', pts: 'Puntos 13 al 18', desc: 'Caja de dirección, juego axial en rótulas, volante, barras de acoplamiento', icon: Shield, color: 'text-[var(--vtx-semanticCryoText)]' },
    { cat: 'Suspensión y Muelles', pts: 'Puntos 19 al 24', desc: 'Bolsas de aire, hojas de muelle rotas, bujes y amortiguadores', icon: Wrench, color: 'text-[var(--vtx-semanticWarnText)]' },
    { cat: 'Quinta Rueda y Acoplamientos', pts: 'Puntos 25 al 30', desc: 'Mandíbulas de enganche, perno rey, seguros de basculamiento', icon: Truck, color: 'text-[var(--vtx-semanticCritText)]' },
    { cat: 'Llantas, Rines y Birlos', pts: 'Puntos 31 al 38', desc: 'Profundidad de dibujo (mín 2mm), ausencia de grietas, birlo completo', icon: Gauge, color: 'text-[var(--vtx-semanticOkText)]' },
    { cat: 'Luces y Sistema Eléctrico', pts: 'Puntos 39 al 44', desc: 'Faros principales, direccionales, luces de reversa y stop, gálibos', icon: Activity, color: 'text-[var(--vtx-semanticCryoText)]' },
    { cat: 'Chasis y Carrocería', pts: 'Puntos 45 al 48', desc: 'Fisuras en largueros, parachoques y ganchos de arrastre', icon: Shield, color: 'text-[var(--vtx-semanticCryoText)]' },
    { cat: 'Fugas Neumáticas & Tanques', pts: 'Puntos 49 al 51', desc: 'Tanques húmedo/seco, válvulas de drenado, compresor de aire', icon: AlertTriangle, color: 'text-[var(--vtx-semanticWarnText)]' },
    { cat: 'Equipo de Seguridad', pts: 'Puntos 52 al 54', desc: 'Extintor vigente, triángulos de advertencia y cinturones', icon: CheckCircle, color: 'text-[var(--vtx-semanticOkText)]' },
  ];

  return (
    <div className="space-y-4">
      <VortexTabs
        activeTab={activeTab}
        onChange={(tabId) => setActiveTab(tabId as PhysicalInspectionTab)}
        tabs={[
          { id: 'inspections', label: 'Inspecciones Físico-Mecánicas SCT', icon: Shield },
          { id: 'pretrip', label: 'Checklist Pre-Viaje (Estatus Operativo)', icon: ClipboardCheck },
          { id: 'checklist54', label: '54 Puntos Críticos Físico-Mecánica', icon: AlertOctagon },
          { id: 'trailers', label: 'Remolques e Inspecciones NOM-035', icon: Truck },
          { id: 'tireVerifier', label: 'Calibración de Presión de Llantas (PSI)', icon: Gauge },
        ]}
      />

      {activeTab === 'inspections' && (
        <div
          className="rounded-xl border p-6 space-y-6 shadow-sm"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <div className="flex flex-col md:flex-row justify-between items-center gap-4">
            <div className="w-full md:w-96">
              <VortexInput
                value={searchTerm}
                onChange={(val) => setSearchTerm(val)}
                placeholder={t('Buscar por folio, unidad económica o inspector...')}
                icon={Search}
                size="sm"
              />
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => setShowNewInspectionModal(true)}
            >
              New Físico-Mecánica Inspection
            </VortexButton>
          </div>

          <VortexDataTable<Nom068PhysicalInspectionDto>
            data={inspections}
            keyExtractor={(insp) => insp.id.toString()}
            emptyMessage="No inspection records found. Click 'New Físico-Mecánica Inspection' to capture one."
            columns={inspectionColumns}
          />
        </div>
      )}

      {activeTab === 'pretrip' && (
        <div
          className="rounded-xl border p-6 space-y-6 shadow-sm"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <div className="flex flex-col md:flex-row justify-between items-center gap-4">
            <div className="text-sm" style={{ color: tokens.textSecondary }}>
              Evaluación previa obligatoria antes de autorizar el folio de despacho y la salida de patio.
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => setShowNewPreTripModal(true)}
            >
              Nuevo Checklist Pre-Viaje
            </VortexButton>
          </div>

          <VortexDataTable<PreTripInspectionRecordDto>
            data={preTrips}
            keyExtractor={(pt) => pt.id.toString()}
            emptyMessage="No hay registros pre-viaje recientes. Registra el primero para habilitar el despacho de flota."
            columns={preTripColumns}
          />
        </div>
      )}

      {activeTab === 'checklist54' && (
        <div
          className="rounded-xl border p-6 space-y-6 shadow-sm"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            {systems54.map((item, idx) => (
              <div
                key={idx}
                className="border rounded-xl p-4 transition-all shadow-sm"
                style={{
                  backgroundColor: tokens.bgSurface,
                  borderColor: tokens.borderDefault,
                }}
              >
                <div className="flex items-center gap-2">
                  <item.icon className={`w-5 h-5 ${item.color}`} />
                  <span className="font-bold" style={{ color: tokens.textPrimary }}>
                    {item.cat}
                  </span>
                </div>
                <div
                  className="mt-1 text-xs font-semibold uppercase"
                  style={{ color: tokens.textSecondary }}
                >
                  {item.pts}
                </div>
                <div className="mt-2 text-xs" style={{ color: tokens.textMuted }}>
                  {item.desc}
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {activeTab === 'trailers' && (
        <div
          className="rounded-xl border p-6 space-y-6 shadow-sm"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            <div
              className="border rounded-xl p-5"
              style={{
                backgroundColor: tokens.bgSurface,
                borderColor: tokens.borderDefault,
              }}
            >
              <h3 className="font-bold text-sm flex items-center gap-2" style={{ color: tokens.textPrimary }}>
                <Truck className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" /> Criterios NOM-035 para Remolque y Semirremolque
              </h3>
              <ul className="mt-3 space-y-2 text-xs" style={{ color: tokens.textSecondary }}>
                <li className="flex items-center gap-2">
                  <Check className="w-3.5 h-3.5 text-[var(--vtx-semanticOkText)]" /> Perno rey (King-Pin): Cero desgaste superior a 3.0mm
                </li>
                <li className="flex items-center gap-2">
                  <Check className="w-3.5 h-3.5 text-[var(--vtx-semanticOkText)]" /> Patines de apoyo: Mecanismo de dos velocidades lubricado
                </li>
                <li className="flex items-center gap-2">
                  <Check className="w-3.5 h-3.5 text-[var(--vtx-semanticOkText)]" /> Válvulas de desfogue y mangueras con sello gladhand sin fugas
                </li>
                <li className="flex items-center gap-2">
                  <Check className="w-3.5 h-3.5 text-[var(--vtx-semanticOkText)]" /> Luces reflejantes perimetrales DOT-C2 reglamentarias al 100%
                </li>
              </ul>
            </div>

            <div
              className="border rounded-xl p-5"
              style={{
                backgroundColor: tokens.bgSurface,
                borderColor: tokens.borderDefault,
              }}
            >
              <h3 className="font-bold text-sm flex items-center gap-2" style={{ color: tokens.textPrimary }}>
                <Shield className="w-4 h-4 text-[var(--vtx-semanticCritText)]" /> Enganche Doble Articulado (Full / Dolly)
              </h3>
              <ul className="mt-3 space-y-2 text-xs" style={{ color: tokens.textSecondary }}>
                <li className="flex items-center gap-2">
                  <Check className="w-3.5 h-3.5 text-[var(--vtx-semanticOkText)]" /> Lanza de tiro de dolly sin deformaciones ni soldaduras fisuradas
                </li>
                <li className="flex items-center gap-2">
                  <Check className="w-3.5 h-3.5 text-[var(--vtx-semanticOkText)]" /> Cadenas de seguridad dobles grado 80 con ganchos de traba
                </li>
                <li className="flex items-center gap-2">
                  <Check className="w-3.5 h-3.5 text-[var(--vtx-semanticOkText)]" /> Sistema antibloqueo ABS activo en todos los ejes del semirremolque
                </li>
              </ul>
            </div>
          </div>
        </div>
      )}

      {activeTab === 'tireVerifier' && (
        <div
          className="rounded-xl border p-6 space-y-6 shadow-sm"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <div
            className="max-w-2xl border rounded-xl p-6"
            style={{
              backgroundColor: tokens.bgSurface,
              borderColor: tokens.borderDefault,
            }}
          >
            <h2 className="text-lg font-bold flex items-center gap-2" style={{ color: tokens.textPrimary }}>
              <Gauge className="w-5 h-5 text-[var(--vtx-semanticCritText)]" /> Verificador de Presión de Neumáticos en Vivo
            </h2>
            <p className="text-xs mt-1" style={{ color: tokens.textSecondary }}>
              Valida en tiempo real la calibración de llantas respecto a la tolerancia operativa de la flota.
            </p>

            <form onSubmit={onVerifyTirePressure} className="mt-5 space-y-4">
              <div className="grid grid-cols-2 gap-4">
                <VortexInput
                  label={t('ID Unidad')}
                  type="number"
                  value={tireUnitId ? String(tireUnitId) : ''}
                  onChange={(val) => setTireUnitId(Number(val) || 0)}
                  min={1}
                  required
                />
                <VortexInput
                  label={t('No. Económico Unidad')}
                  type="text"
                  value={tireUnit}
                  onChange={(val) => setTireUnit(val)}
                  required
                />
              </div>

              <div className="grid grid-cols-2 gap-4">
                <VortexInput
                  label="Posición Neumático (1 al 18)"
                  type="number"
                  value={tirePos.toString()}
                  onChange={(val) => setTirePos(Number(val))}
                  min={1}
                  max={18}
                  required
                />
              </div>

              <div className="grid grid-cols-2 gap-4">
                <VortexInput
                  label="Presión Medida (PSI)"
                  type="number"
                  value={tireMeasured.toString()}
                  onChange={(val) => setTireMeasured(Number(val))}
                  required
                />
                <VortexInput
                  label="Presión Estándar / Nominal (PSI)"
                  type="number"
                  value={tireStandard.toString()}
                  onChange={(val) => setTireStandard(Number(val))}
                  required
                />
              </div>

              <VortexButton
                type="submit"
                variant="primary"
                loading={tireVerifying}
                className="w-full"
              >
                {tireVerifying ? 'Verificando calibración...' : 'Verificar Calibración'}
              </VortexButton>
            </form>

            {tireResult && (
              <div
                className={`mt-5 p-4 rounded-lg border text-sm ${
                  tireResult.isCompliant
                    ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                    : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
                }`}
              >
                <div className="flex items-center gap-2 font-bold">
                  {tireResult.isCompliant ? (
                    <CheckCircle className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
                  ) : (
                    <AlertTriangle className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
                  )}
                  {tireResult.isCompliant ? 'Calibración Aprobada' : 'Alerta de Presión Fuera de Norma'}
                </div>
                <div className="mt-2 text-xs space-y-1">
                  <div>
                    <strong>Presión Medida:</strong> {tireResult.measuredPsi} PSI |{' '}
                    <strong>Estándar:</strong> {tireResult.standardPsi} PSI
                  </div>
                  <div>
                    <strong>Diferencia:</strong> {tireResult.differencePsi} PSI (Máximo permitido: ±
                    {tireResult.maxAllowedTolerancePsi} PSI)
                  </div>
                  <div className="mt-2 font-medium">{tireResult.statusDescription}</div>
                </div>
              </div>
            )}
          </div>
        </div>
      )}
    </div>
  );
};
