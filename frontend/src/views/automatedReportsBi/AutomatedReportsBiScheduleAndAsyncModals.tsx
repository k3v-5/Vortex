import React from 'react';
import {
  VortexModal,
  VortexValidatedInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';

interface ScheduleAndAsyncModalsProps {
  showScheduleModal: boolean;
  setShowScheduleModal: (show: boolean) => void;
  newScheduleCode: string;
  setNewScheduleCode: (val: string) => void;
  newScheduleName: string;
  setNewScheduleName: (val: string) => void;
  newScheduleType: string;
  setNewScheduleType: (val: string) => void;
  newScheduleFormat: string;
  setNewScheduleFormat: (val: string) => void;
  newScheduleFreq: string;
  setNewScheduleFreq: (val: string) => void;
  newScheduleTime: string;
  setNewScheduleTime: (val: string) => void;
  newScheduleEmail: string;
  setNewScheduleEmail: (val: string) => void;
  newScheduleDesc: string;
  setNewScheduleDesc: (val: string) => void;
  handleCreateSchedule: () => Promise<void>;

  showAsyncModal: boolean;
  setShowAsyncModal: (show: boolean) => void;
  newAsyncIdentifier: string;
  setNewAsyncIdentifier: (val: string) => void;
  newAsyncTitle: string;
  setNewAsyncTitle: (val: string) => void;
  newAsyncUser: string;
  setNewAsyncUser: (val: string) => void;
  newAsyncFormat: string;
  setNewAsyncFormat: (val: string) => void;
  handleEnqueueAsync: () => Promise<void>;
}

export const AutomatedReportsBiScheduleAndAsyncModals: React.FC<ScheduleAndAsyncModalsProps> = ({
  showScheduleModal,
  setShowScheduleModal,
  newScheduleCode,
  setNewScheduleCode,
  newScheduleName,
  setNewScheduleName,
  newScheduleType,
  setNewScheduleType,
  newScheduleFormat,
  setNewScheduleFormat,
  newScheduleFreq,
  setNewScheduleFreq,
  newScheduleTime,
  setNewScheduleTime,
  newScheduleEmail,
  setNewScheduleEmail,
  newScheduleDesc,
  setNewScheduleDesc,
  handleCreateSchedule,

  showAsyncModal,
  setShowAsyncModal,
  newAsyncIdentifier,
  setNewAsyncIdentifier,
  newAsyncTitle,
  setNewAsyncTitle,
  newAsyncUser,
  setNewAsyncUser,
  newAsyncFormat,
  setNewAsyncFormat,
  handleEnqueueAsync,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={showScheduleModal}
        onClose={() => setShowScheduleModal(false)}
        title={t('Crear Programación Automática de Reporte')}
        subtitle={t('Defina los parámetros de periodicidad, hora de ejecución y cuentas de correo destinatarias.')}
        maxWidthClass="max-w-xl"
      >
        <div className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <div>
              <VortexValidatedInput
                label="Código de Programación"
                value={newScheduleCode}
                onChange={setNewScheduleCode}
                placeholder="ej. SCH-DIESEL-01"
              />
            </div>
            <div>
              <label className="text-xs font-medium block mb-1">Tipo de Reporte</label>
              <VortexSelect
                value={newScheduleType}
                onChange={(val) => setNewScheduleType(val)}
              >
                <option value="OPERATIVO">OPERATIVO</option>
                <option value="FINANCIERO">FINANCIERO</option>
                <option value="TALLER">TALLER</option>
                <option value="COMBUSTIBLE">COMBUSTIBLE</option>
                <option value="FISCAL">FISCAL</option>
              </VortexSelect>
            </div>
          </div>

          <div>
            <VortexValidatedInput
              label="Nombre Descriptivo del Reporte"
              value={newScheduleName}
              onChange={setNewScheduleName}
              placeholder="ej. Reporte Diario de Rendimiento de Flota"
            />
          </div>

          <div className="grid grid-cols-3 gap-3">
            <div>
              <label className="text-xs font-medium block mb-1">Formato</label>
              <VortexSelect
                value={newScheduleFormat}
                onChange={(val) => setNewScheduleFormat(val)}
              >
                <option value="EXCEL">EXCEL</option>
                <option value="PDF">PDF</option>
                <option value="CSV">CSV</option>
                <option value="JSON">JSON</option>
              </VortexSelect>
            </div>
            <div>
              <label className="text-xs font-medium block mb-1">{t('Frecuencia')}</label>
              <VortexSelect
                value={newScheduleFreq}
                onChange={(val) => setNewScheduleFreq(val)}
              >
                <option value="DIARIO">DIARIO</option>
                <option value="SEMANAL">SEMANAL</option>
                <option value="QUINCENAL">QUINCENAL</option>
                <option value="MENSUAL">MENSUAL</option>
                <option value="HORARIO">HORARIO</option>
              </VortexSelect>
            </div>
            <div>
              <VortexValidatedInput
                label="Hora (HH:mm UTC)"
                value={newScheduleTime}
                onChange={setNewScheduleTime}
                placeholder="07:00"
              />
            </div>
          </div>

          <div>
            <VortexValidatedInput
              label="Correo Electrónico Destinatario"
              value={newScheduleEmail}
              onChange={setNewScheduleEmail}
              placeholder="gerencia@vortexerp.com"
            />
          </div>

          <div>
            <VortexValidatedInput
              label="Descripción / Notas Adicionales"
              value={newScheduleDesc}
              onChange={setNewScheduleDesc}
              placeholder="Notas para el equipo de distribución"
            />
          </div>

          <div className="pt-3 border-t border-[var(--vtx-borderDefault)] flex justify-end gap-3">
            <VortexButton variant="ghost" onClick={() => setShowScheduleModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleCreateSchedule}>
              Crear Programación
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      <VortexModal
        isOpen={showAsyncModal}
        onClose={() => setShowAsyncModal(false)}
        title="Solicitud de Generación Asíncrona en Fondo"
        subtitle={t('Ideal para reportes de alto volumen histórico o con más de 50,000 registros.')}
        maxWidthClass="max-w-md"
      >
        <div className="space-y-4">
          <div>
            <VortexValidatedInput
              label="Identificador del Reporte"
              value={newAsyncIdentifier}
              onChange={setNewAsyncIdentifier}
              placeholder="ej. RPT_KILOMETRAJE_HISTORICO"
            />
          </div>

          <div>
            <VortexValidatedInput
              label="Título del Reporte"
              value={newAsyncTitle}
              onChange={setNewAsyncTitle}
              placeholder="ej. Auditoría Consolidada de Despachos 2026"
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <VortexValidatedInput
                label="Usuario Solicitante"
                value={newAsyncUser}
                onChange={setNewAsyncUser}
                placeholder="usuario"
              />
            </div>
            <div>
              <label className="text-xs font-medium block mb-1">Formato</label>
              <VortexSelect
                value={newAsyncFormat}
                onChange={(val) => setNewAsyncFormat(val)}
              >
                <option value="EXCEL">EXCEL</option>
                <option value="PDF">PDF</option>
                <option value="CSV">CSV</option>
                <option value="ZIP">ZIP</option>
              </VortexSelect>
            </div>
          </div>

          <div className="pt-3 border-t border-[var(--vtx-borderDefault)] flex justify-end gap-3">
            <VortexButton variant="ghost" onClick={() => setShowAsyncModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={handleEnqueueAsync}>
              Encolar Solicitud
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
