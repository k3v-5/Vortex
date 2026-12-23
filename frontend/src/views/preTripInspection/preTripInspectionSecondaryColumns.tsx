import { VortexDataTableColumn } from '../../components/vortex';
import {
  OperationalSafetyChecklistResponseDto,
  SafetyChecklistTemplateResponseDto,
  VehicleSafetyEquipmentResponseDto,
} from '../../types/modular-engine';

export const checklistColumns: VortexDataTableColumn<OperationalSafetyChecklistResponseDto>[] = [
  {
    header: 'Folio Checklist',
    accessor: 'checklistFolio',
    render: (chk) => <span className="font-mono font-semibold text-[var(--vtx-semanticOkText)]">{chk.checklistFolio}</span>,
  },
  {
    header: 'Plantilla',
    accessor: 'templateName',
    render: (chk) => <span className="font-medium text-[var(--vtx-textPrimary)]">{chk.templateName}</span>,
  },
  {
    header: 'Unidad',
    accessor: 'unitEconomicNumber',
    render: (chk) => <span className="font-semibold">{chk.unitEconomicNumber}</span>,
  },
  {
    header: 'Operador',
    accessor: 'driverName',
  },
  {
    header: 'Inspector',
    accessor: 'inspectorName',
  },
  {
    header: 'Cumplimiento (%)',
    accessor: (chk) => `${chk.complianceScore}%`,
    render: (chk) => <span className="font-mono font-semibold text-[var(--vtx-semanticCritText)]">{chk.complianceScore}%</span>,
  },
  {
    header: 'Puntos OK / NG',
    render: (chk) => (
      <span className="text-xs font-mono">
        <span className="text-[var(--vtx-semanticOkText)] font-bold">{chk.passedCheckpoints} OK</span> / <span className="text-[var(--vtx-semanticCritText)] font-bold">{chk.failedCheckpoints} NG</span>
      </span>
    ),
  },
  {
    header: 'Estatus',
    render: (chk) => (
      <span
        className={`inline-flex items-center px-2 py-0.5 rounded-full text-xs font-semibold ${
          chk.resultStatus === 'APROBADO' ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
        }`}
      >
        {chk.resultStatus}
      </span>
    ),
  },
  {
    header: 'Fecha',
    accessor: (chk) => new Date(chk.executionDateUtc).toLocaleString(),
  },
];

export const templateColumns: VortexDataTableColumn<SafetyChecklistTemplateResponseDto>[] = [
  {
    header: 'Código',
    accessor: 'templateCode',
    render: (tmpl) => <span className="font-mono font-semibold text-[var(--vtx-semanticCritText)]">{tmpl.templateCode}</span>,
  },
  {
    header: 'Nombre de Plantilla',
    accessor: 'templateName',
    render: (tmpl) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{tmpl.templateName}</span>,
  },
  {
    header: 'Tipo de Vehículo',
    accessor: 'vehicleType',
  },
  {
    header: 'Versión',
    accessor: 'version',
    render: (tmpl) => <span className="font-mono text-xs">{tmpl.version}</span>,
  },
  {
    header: 'Puntos Totales',
    accessor: 'totalCheckpoints',
    align: 'right',
  },
  {
    header: 'Puntos Obligatorios',
    accessor: 'mandatoryCheckpoints',
    align: 'right',
    render: (tmpl) => <span className="font-mono text-[var(--vtx-semanticOkText)] font-semibold">{tmpl.mandatoryCheckpoints}</span>,
  },
  {
    header: 'Estatus',
    render: (tmpl) =>
      tmpl.isActive ? (
        <span className="inline-flex items-center px-2 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
          Activa
        </span>
      ) : (
        <span className="inline-flex items-center px-2 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
          Inactiva
        </span>
      ),
  },
];

export const equipmentColumns: VortexDataTableColumn<VehicleSafetyEquipmentResponseDto>[] = [
  {
    header: 'Código',
    accessor: 'equipmentCode',
    render: (eq) => <span className="font-mono font-semibold text-[var(--vtx-semanticWarnText)]">{eq.equipmentCode}</span>,
  },
  {
    header: 'Descripción del Accesorio',
    accessor: 'equipmentName',
    render: (eq) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{eq.equipmentName}</span>,
  },
  {
    header: 'Categoría',
    accessor: 'category',
  },
  {
    header: 'Cantidad Mínima',
    accessor: 'standardQuantityRequired',
    align: 'center',
    render: (eq) => <span className="font-mono font-bold">{eq.standardQuantityRequired}</span>,
  },
  {
    header: 'Norma de Referencia',
    accessor: 'normativeReference',
    render: (eq) => <span className="font-mono text-xs">{eq.normativeReference}</span>,
  },
  {
    header: 'Mandatorio en Despacho',
    render: (eq) =>
      eq.isMandatoryForDispatch ? (
        <span className="inline-flex items-center px-2 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]">
          Mandatorio
        </span>
      ) : (
        <span className="inline-flex items-center px-2 py-0.5 rounded-full text-xs font-semibold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
          Opcional
        </span>
      ),
  },
  {
    header: 'Estatus',
    render: (eq) =>
      eq.isActive ? (
        <span className="text-[var(--vtx-semanticOkText)] font-bold text-xs">Activo</span>
      ) : (
        <span className="text-[var(--vtx-textMuted)] text-xs">Inactivo</span>
      ),
  },
];
