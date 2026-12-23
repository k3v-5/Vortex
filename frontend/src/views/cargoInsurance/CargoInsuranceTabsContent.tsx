import React from 'react';
import { Plus } from 'lucide-react';
import { VortexButton, VortexDataTable } from '../../components/vortex';
import {
  VehicleCargoInsurancePolicyDto,
  AccidentSiniestroRecordDto,
  CargoDamageClaimRecordDto,
  InsuranceIndemnificationRecoveryDto,
} from '../../types/modular-engine';
import { CargoInsuranceTabType } from './types';
import {
  getPoliciesColumns,
  getSiniestrosColumns,
  getClaimsColumns,
  getIndemnificationsColumns,
} from './cargoInsuranceColumns';

interface CargoInsuranceTabsContentProps {
  activeTab: CargoInsuranceTabType;
  policies: VehicleCargoInsurancePolicyDto[];
  siniestros: AccidentSiniestroRecordDto[];
  claims: CargoDamageClaimRecordDto[];
  indemnifications: InsuranceIndemnificationRecoveryDto[];
  setIsPolicyModalOpen: (open: boolean) => void;
  setIsSiniestroModalOpen: (open: boolean) => void;
  setIsClaimModalOpen: (open: boolean) => void;
  setIsRecoveryModalOpen: (open: boolean) => void;
  onDictaminar: (id: number) => void;
  onResolveClaim: (id: number) => void;
}

export const CargoInsuranceTabsContent: React.FC<CargoInsuranceTabsContentProps> = ({
  activeTab,
  policies,
  siniestros,
  claims,
  indemnifications,
  setIsPolicyModalOpen,
  setIsSiniestroModalOpen,
  setIsClaimModalOpen,
  setIsRecoveryModalOpen,
  onDictaminar,
  onResolveClaim,
}) => {
  return (
    <div className="p-6">
      {activeTab === 'policies' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between">
            <div>
              <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">Pólizas de Seguro Vehicular y Cobertura de Carga</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">Pólizas anuales, sumas aseguradas, deducibles pactados y endosos transfronterizos DOT</p>
            </div>
            <VortexButton
              icon={Plus}
              size="sm"
              onClick={() => setIsPolicyModalOpen(true)}
            >
              Nueva Póliza
            </VortexButton>
          </div>

          <VortexDataTable
            columns={getPoliciesColumns()}
            data={policies}
            keyExtractor={(p) => p.id}
            emptyMessage="No hay pólizas registradas para esta empresa."
          />
        </div>
      )}

      {activeTab === 'siniestros' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between">
            <div>
              <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">Bitácora de Siniestros Viales y Eventos en Carretera</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">Reportes de cabina, colisiones, volcaduras, peritajes y situación legal</p>
            </div>
            <VortexButton
              icon={Plus}
              size="sm"
              onClick={() => setIsSiniestroModalOpen(true)}
            >
              Reportar Siniestro
            </VortexButton>
          </div>

          <VortexDataTable
            columns={getSiniestrosColumns(onDictaminar)}
            data={siniestros}
            keyExtractor={(s) => s.id}
            emptyMessage="No hay siniestros registrados para esta empresa."
          />
        </div>
      )}

      {activeTab === 'claims' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between">
            <div>
              <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">Reclamaciones y Averías de Mercancía por Cliente</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Liquidación de deducibles, protección laboral LFT Art. 110 (Tope 1 mes salario) y finiquitos de carga
              </p>
            </div>
            <VortexButton
              icon={Plus}
              size="sm"
              onClick={() => setIsClaimModalOpen(true)}
            >
              Nueva Reclamación
            </VortexButton>
          </div>

          <VortexDataTable
            columns={getClaimsColumns(onResolveClaim)}
            data={claims}
            keyExtractor={(c) => c.id}
            emptyMessage="No hay reclamaciones de carga registradas."
          />
        </div>
      )}

      {activeTab === 'indemnifications' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between">
            <div>
              <h3 className="text-base font-bold text-[var(--vtx-textPrimary)]">Indemnizaciones y Recuperaciones de Seguros Cobradas</h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">Depósitos SPEI, finiquitos de aseguradora, conciliación en tesorería e ingreso neto</p>
            </div>
            <VortexButton
              icon={Plus}
              size="sm"
              onClick={() => setIsRecoveryModalOpen(true)}
            >
              Registrar Cobro
            </VortexButton>
          </div>

          <VortexDataTable
            columns={getIndemnificationsColumns()}
            data={indemnifications}
            keyExtractor={(r) => r.id}
            emptyMessage="No hay indemnizaciones registradas para esta empresa."
          />
        </div>
      )}
    </div>
  );
};
