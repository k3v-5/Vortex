import React, { useState } from 'react';
import { CheckCircle, XCircle } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import { OperatorEligibilityResult } from '../../types/modular-engine';
import { EmployeeIncidentFormData } from './employeesAndPayrollTypes';

interface EmployeeIncidentModalProps {
  isOpen: boolean;
  onClose: () => void;
  employeeName: string;
  onSubmit: (formData: EmployeeIncidentFormData) => Promise<void>;
  tokens: any;
}

export const EmployeeIncidentModal: React.FC<EmployeeIncidentModalProps> = ({
  isOpen,
  onClose,
  employeeName,
  onSubmit,
  tokens,
}) => {
  const { t } = useVortexI18n();
  const [formData, setFormData] = useState<EmployeeIncidentFormData>({
    type: 'FALTA_INJUSTIFICADA',
    startDate: new Date().toISOString().split('T')[0],
    endDate: new Date().toISOString().split('T')[0],
    days: 1,
    amount: 500,
    comments: 'Unplanned absence',
  });

  if (!isOpen) return null;

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onSubmit(formData);
  };

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={`Registrar Incidencia Operativa · ${employeeName}`}
      subtitle="Registrar permiso, falta injustificada, sanción disciplinaria o bono"
      maxWidthClass="max-w-md"
    >
      <form onSubmit={handleSubmit} className="p-5 space-y-3 text-xs">
        <VortexSelect
          label="Clasificación de Incidencia:"
          value={formData.type}
          onChange={(val) => setFormData({ ...formData, type: val })}
          options={[
            { value: 'FALTA_INJUSTIFICADA', label: 'Falta Injustificada' },
            { value: 'INCAPACIDAD_IMSS', label: 'Incapacidad Médica (IMSS)' },
            { value: 'VACACIONES', label: 'Vacaciones Autorizadas' },
            { value: 'PERMISO_SIN_GOCE', label: 'Permiso sin Goce de Sueldo' },
            { value: 'BONO_EXTRAORDINARIO', label: 'Bono Extraordinario' },
            { value: 'SUSPENSION', label: 'Suspensión Disciplinaria' },
          ]}
        />

        <div className="grid grid-cols-2 gap-2">
          <VortexInput
            type="date"
            label="Fecha Inicio:"
            value={formData.startDate}
            onChange={(val) => setFormData({ ...formData, startDate: val })}
            required
          />
          <VortexInput
            type="date"
            label="Fecha Fin:"
            value={formData.endDate}
            onChange={(val) => setFormData({ ...formData, endDate: val })}
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-2">
          <VortexInput
            type="number"
            label="Cantidad de Días:"
            value={formData.days}
            onChange={(val) => setFormData({ ...formData, days: Number(val) })}
            required
          />
          <VortexInput
            type="number"
            label="Monto (+Bono / -Deducción):"
            value={formData.amount}
            onChange={(val) => setFormData({ ...formData, amount: Number(val) })}
            required
          />
        </div>

        <VortexTextarea
          label="Comentarios / Justificación Operativa:"
          value={formData.comments}
          onChange={(val) => setFormData({ ...formData, comments: val })}
          rows={2}
          required
        />

        <div
          className="flex items-center justify-end gap-2 pt-3 border-t"
          style={{ borderColor: tokens.borderDefault }}
        >
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm">
            Aplicar Incidencia
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface DriverEligibilityModalProps {
  isOpen: boolean;
  onClose: () => void;
  result: OperatorEligibilityResult | null;
  tokens: any;
}

export const DriverEligibilityModal: React.FC<DriverEligibilityModalProps> = ({
  isOpen,
  onClose,
  result,
  tokens,
}) => {
  if (!isOpen || !result) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Verificación de Aptitud y Cumplimiento de Despacho"
      subtitle="Validación automática contra políticas corporativas vigentes y estándares SICT"
      maxWidthClass="max-w-md"
      footer={
        <div className="flex justify-end">
          <VortexButton variant="secondary" size="sm" onClick={onClose}>
            Entendido
          </VortexButton>
        </div>
      }
    >
      <div className="p-5 space-y-4 text-xs">
        <div>
          <span
            className="text-[10px] font-mono uppercase tracking-wider block"
            style={{ color: tokens.textMuted }}
          >
            OPERADOR EVALUADO
          </span>
          <span className="text-base font-bold">{result.employeeName}</span>
        </div>

        <div
          className="p-4 rounded-[6px] border flex items-start gap-3"
          style={{
            backgroundColor: result.isEligible
              ? tokens.semanticOkBg
              : tokens.semanticCritBg,
            borderColor: result.isEligible
              ? tokens.semanticOkBorder
              : tokens.semanticCritBorder,
            color: result.isEligible ? tokens.semanticOkText : tokens.semanticCritText,
          }}
        >
          {result.isEligible ? (
            <CheckCircle className="w-5 h-5 shrink-0 mt-0.5" />
          ) : (
            <XCircle className="w-5 h-5 shrink-0 mt-0.5" />
          )}
          <div>
            <div className="font-bold text-sm">
              {result.isEligible
                ? 'AUTORIZADO PARA DESPACHO DE VIAJE'
                : 'DESPACHO BLOQUEADO POR POLÍTICA'}
            </div>
            <div className="text-xs mt-1 leading-relaxed">{result.message}</div>
          </div>
        </div>

        <div
          className="p-3 rounded-[6px] border grid grid-cols-2 gap-2 font-mono"
          style={{
            backgroundColor: tokens.bgElevated,
            borderColor: tokens.borderDefault,
          }}
        >
          <div>
            <span className="block text-[10px]" style={{ color: tokens.textMuted }}>
              Categoría de Licencia
            </span>
            <span className="font-semibold">{result.licenseType || 'Federal'}</span>
          </div>
          <div>
            <span className="block text-[10px]" style={{ color: tokens.textMuted }}>
              Margen de Vigencia SICT
            </span>
            <span className="font-bold">{result.daysUntilLicenseExpiry} días</span>
          </div>
        </div>
      </div>
    </VortexModal>
  );
};
