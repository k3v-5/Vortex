import React from 'react';
import { Plus } from 'lucide-react';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
  VortexDataTableColumn,
 useVortexI18n, } from '../../components/vortex';
import type { VehicleEnvironmentalVerificationDto } from '../../types/modular-engine';

interface VerificationsTabProps {
  verifications: VehicleEnvironmentalVerificationDto[];
  columns: VortexDataTableColumn<VehicleEnvironmentalVerificationDto>[];
  filter: string;
  setFilter: (val: string) => void;
  statusFilter: string;
  setStatusFilter: (val: string) => void;
  onOpenModal: () => void;
}

export const VerificationsTab: React.FC<VerificationsTabProps> = ({
  verifications,
  columns,
  filter,
  setFilter,
  statusFilter,
  setStatusFilter,
  onOpenModal,
}) => {
  const { t } = useVortexI18n();
  const filteredVerifications = verifications.filter((v) => {
    const matchesTxt =
      v.economicNumber.toLowerCase().includes(filter.toLowerCase()) ||
      v.verificationCertificateFolio.toLowerCase().includes(filter.toLowerCase()) ||
      v.verificationCenterName.toLowerCase().includes(filter.toLowerCase());
    const matchesStatus = statusFilter === 'TODOS' || v.status === statusFilter;
    return matchesTxt && matchesStatus;
  });

  return (
    <div className="space-y-4">
      <div className="flex flex-col sm:flex-row items-center justify-between gap-4">
        <div className="flex items-center gap-3 w-full sm:w-auto">
          <div className="w-full sm:w-80">
            <VortexInput
              placeholder={t('Buscar por unidad, folio o verificentro...')}
              value={filter}
              onChange={(val) => setFilter(val)}
            />
          </div>

          <div className="w-48">
            <VortexSelect
              value={statusFilter}
              onChange={(val) => setStatusFilter(val)}
              options={[
                { value: 'TODOS', label: 'Todos los Estatus' },
                { value: 'Aprobado', label: 'Aprobado' },
                { value: 'Condicionado', label: 'Condicionado' },
                { value: 'Rechazado', label: 'Rechazado' },
                { value: 'Vencido', label: 'Vencido' },
              ]}
            />
          </div>
        </div>

        <VortexButton
          variant="primary"
          onClick={onOpenModal}
          icon={Plus}
        >
          Nueva Verificación
        </VortexButton>
      </div>

      <VortexDataTable
        columns={columns}
        data={filteredVerifications}
        emptyMessage="No se encontraron registros de verificación vehicular."
      />
    </div>
  );
};
