import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import {
  EmployeeVacationTabId,
  VacationLeaveRequestDto,
  VacationLeaveBalanceDto,
  VacationNonTakenSettlementDto,
  EmployeeWorkIncidentDto,
  OfficialHolidayCalendarDto,
} from './types';
import {
  createRequestsColumns,
  balancesColumns,
  settlementsColumns,
  incidentsColumns,
  holidaysColumns,
} from './employeeVacationColumns';

interface EmployeeVacationTabsContentProps {
  activeTab: EmployeeVacationTabId;
  requests: VacationLeaveRequestDto[];
  balances: VacationLeaveBalanceDto[];
  settlements: VacationNonTakenSettlementDto[];
  incidents: EmployeeWorkIncidentDto[];
  holidays: OfficialHolidayCalendarDto[];
  searchTerm: string;
  setSearchTerm: (term: string) => void;
  loadData: () => Promise<void>;
  setShowRequestModal: (show: boolean) => void;
  setShowBalanceModal: (show: boolean) => void;
  setShowSettlementModal: (show: boolean) => void;
  setShowIncidentModal: (show: boolean) => void;
  setShowHolidayModal: (show: boolean) => void;
  onApproveRequest: (r: VacationLeaveRequestDto) => void;
  onRejectRequest: (r: VacationLeaveRequestDto) => void;
}

export const EmployeeVacationTabsContent: React.FC<EmployeeVacationTabsContentProps> = ({
  activeTab,
  requests,
  balances,
  settlements,
  incidents,
  holidays,
  searchTerm,
  setSearchTerm,
  loadData,
  setShowRequestModal,
  setShowBalanceModal,
  setShowSettlementModal,
  setShowIncidentModal,
  setShowHolidayModal,
  onApproveRequest,
  onRejectRequest,
}) => {
  const { t } = useVortexI18n();
  const requestsColumns = createRequestsColumns(onApproveRequest, onRejectRequest);

  return (
    <>
      {activeTab === 'requests' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
            <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Programación y Autorización de Vacaciones</h2>
            <div className="flex gap-2">
              <VortexButton
                variant="primary"
                onClick={() => setShowRequestModal(true)}
                icon={Plus}
              >
                Nueva Solicitud de Vacaciones
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            columns={requestsColumns}
            data={requests}
            emptyMessage="No hay solicitudes de vacaciones registradas."
          />
        </div>
      )}

      {activeTab === 'balances' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
            <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Control de Saldos LFT (Reforma Vacaciones Dignas)</h2>
            <div className="flex items-center gap-2">
              <div className="w-64">
                <VortexInput
                  placeholder={t('Buscar colaborador...')}
                  value={searchTerm}
                  onChange={(val) => setSearchTerm(val)}
                />
              </div>
              <VortexButton
                variant="secondary"
                onClick={loadData}
              >
                
                {t('Buscar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                onClick={() => setShowBalanceModal(true)}
                icon={Plus}
              >
                Alta / Recálculo de Saldo LFT
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            columns={balancesColumns}
            data={balances}
            emptyMessage="No hay saldos registrados para esta empresa."
          />
        </div>
      )}

      {activeTab === 'settlements' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
            <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Compensación Económica de Vacaciones No Disfrutadas</h2>
            <div className="flex gap-2">
              <VortexButton
                variant="success"
                onClick={() => setShowSettlementModal(true)}
                icon={Plus}
              >
                Registrar Finiquito de Vacaciones
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            columns={settlementsColumns}
            data={settlements}
            emptyMessage="No hay compensaciones de vacaciones no gozadas registradas."
          />
        </div>
      )}

      {activeTab === 'incidents' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
            <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Bitácora de Incidencias de Asistencia y Justificaciones</h2>
            <div className="flex gap-2">
              <VortexButton
                variant="danger"
                onClick={() => setShowIncidentModal(true)}
                icon={Plus}
              >
                
                {t('Registrar Incidencia')}
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            columns={incidentsColumns}
            data={incidents}
            emptyMessage="No hay incidencias registradas en la bitácora."
          />
        </div>
      )}

      {activeTab === 'holidays' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center gap-4">
            <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Calendario Oficial de Días Festivos y Descanso (LFT Art. 74)</h2>
            <div className="flex gap-2">
              <VortexButton
                variant="primary"
                onClick={() => setShowHolidayModal(true)}
                icon={Plus}
              >
                Registrar Día Festivo
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            columns={holidaysColumns}
            data={holidays}
            emptyMessage="No hay días festivos programados para este ejercicio."
          />
        </div>
      )}
    </>
  );
};
