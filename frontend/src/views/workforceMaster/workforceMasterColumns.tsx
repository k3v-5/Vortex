import { Eye, UserX } from 'lucide-react';
import type { EmployeeMasterDto } from './types';
import {
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
  type VortexDataGridColumn,
} from '../../components/vortex';

interface GetEmployeeColumnsParams {
  handleOpenEmployeeDetail: (emp: EmployeeMasterDto) => void;
  handleOpenTerminate: (emp: EmployeeMasterDto) => void;
}

export const getEmployeeColumns = ({
  handleOpenEmployeeDetail,
  handleOpenTerminate,
}: GetEmployeeColumnsParams): VortexDataGridColumn<EmployeeMasterDto>[] => [
  {
    key: 'employeeNumber',
    header: 'Nómina',
    width: 130,
    render: (row) => (
      <div className="flex items-center gap-2">
        <span className="font-mono font-semibold text-[var(--vtx-semanticCryoText)]">{row.employeeNumber}</span>
        <VortexCopyChip value={row.employeeNumber} />
      </div>
    ),
  },
  {
    key: 'fullName',
    header: 'Nombre Completo',
    width: 240,
    render: (row) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{row.fullName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{row.positionTitle}</div>
      </div>
    ),
  },
  {
    key: 'workerType',
    header: 'Tipo de Personal',
    width: 170,
    render: (row) => {
      const typeMap: Record<string, string> = {
        OPERATOR_LONG_HAUL: 'Operador Foráneo',
        OPERATOR_LOCAL: 'Operador Local / B1',
        MECHANIC: 'Taller / Mecánico',
        ADMINISTRATIVE: 'Administrativo',
        PATIO_YARD: 'Maniobrista Patio',
      };
      const label = typeMap[row.workerType] || row.workerType;
      return <VortexStatusBadge status={row.workerType} labelOverride={label} />;
    },
  },
  {
    key: 'departmentName',
    header: 'Departamento',
    width: 160,
    render: (row) => <span className="text-[var(--vtx-textPrimary)]">{row.departmentName}</span>,
  },
  {
    key: 'rfc',
    header: 'RFC / CURP',
    width: 180,
    render: (row) => (
      <div className="text-xs font-mono">
        <div className="text-[var(--vtx-textPrimary)]">{row.rfc}</div>
        <div className="text-[var(--vtx-textMuted)]">{row.curp}</div>
      </div>
    ),
  },
  {
    key: 'socialSecurity',
    header: 'NSS & SBC',
    width: 160,
    render: (row) => (
      <div className="text-xs font-mono">
        <div className="text-[var(--vtx-textPrimary)]">{row.socialSecurity?.socialSecurityNumber || 'SIN REGISTRO'}</div>
        {row.socialSecurity && (
          <div className="text-[var(--vtx-semanticOkText)]">
            SBC: ${row.socialSecurity.baseContributionSalarySbc.toFixed(2)}
          </div>
        )}
      </div>
    ),
  },
  {
    key: 'dailyWage',
    header: 'Salario Diario',
    width: 130,
    align: 'right',
    render: (row) => (
      <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">
        ${Number(row.employmentRecord?.dailyWage || 0).toFixed(2)}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    width: 120,
    align: 'center',
    render: (row) => <VortexStatusBadge status={row.employmentStatus} />,
  },
  {
    key: 'actions',
    header: 'Acciones',
    width: 180,
    align: 'center',
    render: (row) => (
      <div className="flex items-center justify-center gap-2">
        <VortexButton
          variant="ghost"
          size="sm"
          onClick={() => handleOpenEmployeeDetail(row)}
        >
          <Eye className="w-3.5 h-3.5 mr-1" /> Expediente
        </VortexButton>
        {row.employmentStatus === 'ACTIVE' && (
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => handleOpenTerminate(row)}
          >
            <UserX className="w-3.5 h-3.5 text-[var(--vtx-semanticCritText)] mr-1" /> Baja
          </VortexButton>
        )}
      </div>
    ),
  },
];
