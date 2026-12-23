import React from 'react';
import {
  Shield,
  FileText,
  Activity,
  CreditCard,
  Plus,
  Search,
  Send,
} from 'lucide-react';
import {
  VortexTabs,
  VortexInput,
  VortexButton,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import {
  EmployeeSocialSecurityTab,
  RetentionSubTab,
  EmployeeSocialSecurityProfileDto,
  SocialSecurityMovementDto,
  ImssMedicalDisabilityDto,
  InfonavitLoanRetentionDto,
  FonacotRetentionCreditDto,
  SocialSecurityTaxReportDto,
} from './employeeSocialSecurityTypes';

interface TabsProps {
  activeTab: EmployeeSocialSecurityTab;
  setActiveTab: (tab: EmployeeSocialSecurityTab) => void;
  retentionSubTab: RetentionSubTab;
  setRetentionSubTab: (subTab: RetentionSubTab) => void;
  searchFilter: string;
  setSearchFilter: (filter: string) => void;

  filteredProfiles: EmployeeSocialSecurityProfileDto[];
  movements: SocialSecurityMovementDto[];
  disabilities: ImssMedicalDisabilityDto[];
  infonavitRetentions: InfonavitLoanRetentionDto[];
  fonacotCredits: FonacotRetentionCreditDto[];
  taxReports: SocialSecurityTaxReportDto[];

  profileColumns: any[];
  movementColumns: any[];
  disabilityColumns: any[];
  infonavitColumns: any[];
  fonacotColumns: any[];
  taxReportColumns: any[];

  setShowProfileModal: (show: boolean) => void;
  setShowMovementModal: (show: boolean) => void;
  setShowDisabilityModal: (show: boolean) => void;
  setShowInfonavitModal: (show: boolean) => void;
  setShowFonacotModal: (show: boolean) => void;
  setShowTaxReportModal: (show: boolean) => void;
}

const TABS = [
  { id: 'profiles', label: 'Padrón & Expedientes IMSS', icon: Shield },
  { id: 'movements', label: 'Movimientos IDSE / SUA', icon: Send },
  { id: 'disabilities', label: 'Incapacidades Médicas', icon: Activity },
  { id: 'retentions', label: 'Retenciones INFONAVIT / FONACOT', icon: CreditCard },
  { id: 'taxReports', label: 'Cédulas EMA / EBA & SIPARE', icon: FileText },
];

export const EmployeeSocialSecurityTabs: React.FC<TabsProps> = ({
  activeTab,
  setActiveTab,
  retentionSubTab,
  setRetentionSubTab,
  searchFilter,
  setSearchFilter,
  filteredProfiles,
  movements,
  disabilities,
  infonavitRetentions,
  fonacotCredits,
  taxReports,
  profileColumns,
  movementColumns,
  disabilityColumns,
  infonavitColumns,
  fonacotColumns,
  taxReportColumns,
  setShowProfileModal,
  setShowMovementModal,
  setShowDisabilityModal,
  setShowInfonavitModal,
  setShowFonacotModal,
  setShowTaxReportModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexTabs
        tabs={TABS}
        activeTab={activeTab}
        onChangeTab={(tabId) => setActiveTab(tabId as EmployeeSocialSecurityTab)}
      />

      {activeTab === 'profiles' && (
        <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] shadow-sm space-y-4">
          <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3">
            <div className="flex-1 max-w-md">
              <VortexInput
                value={searchFilter}
                onChange={(val) => setSearchFilter(val)}
                placeholder={t('Buscar por colaborador, NSS, CURP o RFC...')}
                leadingIcon={Search}
              />
            </div>

            <VortexButton
              variant="primary"
              onClick={() => setShowProfileModal(true)}
              icon={Plus}
            >
              Nuevo Expediente IMSS
            </VortexButton>
          </div>

          <VortexDataTable
            columns={profileColumns}
            data={filteredProfiles}
            emptyMessage="No se encontraron expedientes registrados para esta empresa."
          />
        </div>
      )}

      {activeTab === 'movements' && (
        <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] shadow-sm space-y-4">
          <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3">
            <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Bitácora de Lotes y Movimientos Afiliatorios IDSE</h2>
            <VortexButton
              variant="primary"
              onClick={() => setShowMovementModal(true)}
              icon={Plus}
            >
              Nuevo Movimiento Afiliatorio
            </VortexButton>
          </div>

          <VortexDataTable
            columns={movementColumns}
            data={movements}
            emptyMessage="No hay movimientos registrados para esta empresa."
          />
        </div>
      )}

      {activeTab === 'disabilities' && (
        <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] shadow-sm space-y-4">
          <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3">
            <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Control Integral de Certificados de Incapacidad IMSS</h2>
            <VortexButton
              variant="primary"
              onClick={() => setShowDisabilityModal(true)}
              icon={Plus}
            >
              Registrar Certificado Incapacidad
            </VortexButton>
          </div>

          <VortexDataTable
            columns={disabilityColumns}
            data={disabilities}
            emptyMessage="No hay certificados de incapacidad médica registrados."
          />
        </div>
      )}

      {activeTab === 'retentions' && (
        <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] shadow-sm space-y-4">
          <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3 border-b border-[var(--vtx-borderDefault)] pb-3">
            <div className="flex items-center gap-2">
              <VortexButton
                variant={retentionSubTab === 'infonavit' ? 'primary' : 'secondary'}
                size="sm"
                onClick={() => setRetentionSubTab('infonavit')}
              >
                INFONAVIT ({infonavitRetentions.length})
              </VortexButton>
              <VortexButton
                variant={retentionSubTab === 'fonacot' ? 'primary' : 'secondary'}
                size="sm"
                onClick={() => setRetentionSubTab('fonacot')}
              >
                FONACOT ({fonacotCredits.length})
              </VortexButton>
            </div>

            {retentionSubTab === 'infonavit' ? (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => setShowInfonavitModal(true)}
                icon={Plus}
              >
                Registrar Retención INFONAVIT
              </VortexButton>
            ) : (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => setShowFonacotModal(true)}
                icon={Plus}
              >
                Registrar Crédito FONACOT
              </VortexButton>
            )}
          </div>

          {retentionSubTab === 'infonavit' && (
            <VortexDataTable
              columns={infonavitColumns}
              data={infonavitRetentions}
              emptyMessage="No hay créditos INFONAVIT registrados."
            />
          )}

          {retentionSubTab === 'fonacot' && (
            <VortexDataTable
              columns={fonacotColumns}
              data={fonacotCredits}
              emptyMessage="No hay créditos FONACOT registrados."
            />
          )}
        </div>
      )}

      {activeTab === 'taxReports' && (
        <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] shadow-sm space-y-4">
          <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-3">
            <h2 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Cédulas de Emisión Mensual / Bimestral IMSS (EMA / EBA)</h2>
            <VortexButton
              variant="primary"
              onClick={() => setShowTaxReportModal(true)}
              icon={Plus}
            >
              Generar Cédula Mensual SIPARE
            </VortexButton>
          </div>

          <VortexDataTable
            columns={taxReportColumns}
            data={taxReports}
            emptyMessage="No hay cédulas de liquidación generadas para este ejercicio."
          />
        </div>
      )}
    </>
  );
};
