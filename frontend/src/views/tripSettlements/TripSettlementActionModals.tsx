import React from 'react';
import { ShieldCheck, AlertTriangle } from 'lucide-react';
import {
  useVortexTheme,
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import type { TripSettlementState } from './useTripSettlementState';
import type { useTripSettlementOperations } from './useTripSettlementOperations';

interface TripSettlementActionModalsProps {
  state: TripSettlementState;
  operations: ReturnType<typeof useTripSettlementOperations>;
}

export const TripSettlementActionModals: React.FC<TripSettlementActionModalsProps> = ({ state, operations }) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const {
    isAuthModalOpen,
    setIsAuthModalOpen,
    isCancelModalOpen,
    setIsCancelModalOpen,
    isNewLasherReceiptModalOpen,
    setIsNewLasherReceiptModalOpen,
    isGroupLashersModalOpen,
    setIsGroupLashersModalOpen,
    isNewLayoutModalOpen,
    setIsNewLayoutModalOpen,
    selectedSettlement,
    authForm,
    setAuthForm,
    cancelReason,
    setCancelReason,
    newLasherReceiptForm,
    setNewLasherReceiptForm,
    groupLashersForm,
    setGroupLashersForm,
    newLayoutForm,
    setNewLayoutForm,
    actionLoading,
  } = state;

  const {
    handleAuthorizeSettlement,
    handleCancelSettlement,
    handleCreateLasherReceipt,
    handleGroupLashers,
    handleGenerateLayout,
  } = operations;

  return (
    <>
      {/* Modal: Autorizar Liquidación */}
      <VortexModal
        tokens={tokens}
        isOpen={isAuthModalOpen}
        onClose={() => setIsAuthModalOpen(false)}
        title={`Autorizar Liquidación - ${selectedSettlement?.folio || ''}`}
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={handleAuthorizeSettlement} className="space-y-4">
          <div className="p-3 rounded-lg bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] text-xs text-[var(--vtx-semanticWarnText)] flex items-start gap-2">
            <ShieldCheck className="w-4 h-4 mt-0.5 shrink-0" />
            <span>
              La liquidación por <strong>${selectedSettlement?.netPayableAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</strong> será validada contra las políticas del tenant y quedará lista para dispersión bancaria.
            </span>
          </div>

          <div>
            <label className="text-xs font-semibold block mb-1">Decisión de Autorización</label>
            <VortexSelect
              value={authForm.decision}
              onChange={(val) => setAuthForm((prev) => ({ ...prev, decision: val }))}
              size="sm"
              options={[
                { value: 'AUTORIZADA', label: 'AUTORIZADA (Aprobar para pago)' },
                { value: 'RECHAZADA', label: 'RECHAZADA (No procedente)' },
                { value: 'DESAUTORIZADA', label: 'DESAUTORIZADA (Devolver a borrador)' },
              ]}
            />
          </div>

          <div>
            <label className="text-xs font-semibold block mb-1">Rol de Autorización</label>
            <VortexSelect
              value={authForm.userRole}
              onChange={(val) => setAuthForm((prev) => ({ ...prev, userRole: val }))}
              size="sm"
              options={[
                { value: 'DIRECCION', label: 'Dirección General / Ejecutiva' },
                { value: 'FINANZAS', label: 'Gerencia de Finanzas y Tesorería' },
              ]}
            />
          </div>

          <div>
            <label className="text-xs font-semibold block mb-1">Comentarios / Justificación</label>
            <VortexTextarea
              rows={3}
              value={authForm.reason || ''}
              onChange={(val) => setAuthForm((prev) => ({ ...prev, reason: val }))}
              size="sm"
            />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="ghost" onClick={() => setIsAuthModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
              {actionLoading ? 'Procesando...' : 'Confirmar Resolución'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal: Cancelar Liquidación */}
      <VortexModal
        tokens={tokens}
        isOpen={isCancelModalOpen}
        onClose={() => setIsCancelModalOpen(false)}
        title={`Cancelar Liquidación - ${selectedSettlement?.folio || ''}`}
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={handleCancelSettlement} className="space-y-4">
          <div className="p-3 rounded-lg bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-xs text-[var(--vtx-semanticCritText)] flex items-start gap-2">
            <AlertTriangle className="w-4 h-4 mt-0.5 shrink-0" />
            <span>
              Esta acción marcará la liquidación como cancelada y liberará los viajes asociados para ser liquidados en otro periodo.
            </span>
          </div>

          <div>
            <label className="text-xs font-semibold block mb-1">Motivo de Cancelación</label>
            <VortexTextarea
              rows={3}
              placeholder={t('Indique el motivo por el cual se cancela la liquidación...')}
              value={cancelReason}
              onChange={(val) => setCancelReason(val)}
              size="sm"
            />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="ghost" onClick={() => setIsCancelModalOpen(false)}>
              
              {t('Volver')}
            </VortexButton>
            <VortexButton variant="danger" type="submit" loading={actionLoading} disabled={actionLoading || !cancelReason}>
              {actionLoading ? 'Cancelando...' : 'Cancelar Liquidación'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal: Registrar Maniobra de Amarrador */}
      <VortexModal
        tokens={tokens}
        isOpen={isNewLasherReceiptModalOpen}
        onClose={() => setIsNewLasherReceiptModalOpen(false)}
        title="Registrar Maniobra de Amarrador / Maniobrista"
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={handleCreateLasherReceipt} className="space-y-4">
          <div>
            <label className="text-xs font-semibold block mb-1">Nombre del Trabajador</label>
            <VortexInput
              value={newLasherReceiptForm.lasherWorkerName}
              onChange={(val) => setNewLasherReceiptForm((prev) => ({ ...prev, lasherWorkerName: val }))}
              size="sm"
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="text-xs font-semibold block mb-1">{t('RFC')}</label>
              <VortexInput
                value={newLasherReceiptForm.lasherWorkerTaxId}
                onChange={(val) => setNewLasherReceiptForm((prev) => ({ ...prev, lasherWorkerTaxId: val }))}
                size="sm"
              />
            </div>
            <div>
              <label className="text-xs font-semibold block mb-1">Tipo de Maniobra</label>
              <VortexSelect
                value={newLasherReceiptForm.operationType}
                onChange={(val) => setNewLasherReceiptForm((prev) => ({ ...prev, operationType: val }))}
                size="sm"
                options={[
                  { value: 'AMARRE', label: 'AMARRE DE CARGA' },
                  { value: 'ENLONADO', label: 'ENLONADO / PROTECCIÓN' },
                  { value: 'MANIOBRA_PATIO', label: 'MANIOBRA DE PATIO' },
                ]}
              />
            </div>
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="text-xs font-semibold block mb-1">Unidad / Tractor</label>
              <VortexInput
                value={newLasherReceiptForm.economicNumber}
                onChange={(val) => setNewLasherReceiptForm((prev) => ({ ...prev, economicNumber: val }))}
                size="sm"
              />
            </div>
            <div>
              <label className="text-xs font-semibold block mb-1">Importe Bruto ($)</label>
              <VortexInput
                type="number"
                value={newLasherReceiptForm.grossPayAmount.toString()}
                onChange={(val) => setNewLasherReceiptForm((prev) => ({ ...prev, grossPayAmount: parseFloat(val) || 0 }))}
                size="sm"
              />
            </div>
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="ghost" onClick={() => setIsNewLasherReceiptModalOpen(false)}>
              
              {t('Cerrar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
              {actionLoading ? 'Registrando...' : 'Guardar Recibo'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal: Agrupar Recibos de Amarradores para Nómina */}
      <VortexModal
        tokens={tokens}
        isOpen={isGroupLashersModalOpen}
        onClose={() => setIsGroupLashersModalOpen(false)}
        title={t('Agrupar Recibos de Amarradores para Nómina')}
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={handleGroupLashers} className="space-y-4">
          <p className="text-xs text-[var(--vtx-textMuted)]">
            Se agruparán los recibos en estado GENERADO dentro del rango de fechas especificado para consolidar el monto neto y emitir el reporte de nómina.
          </p>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="text-xs font-semibold block mb-1">{t('Fecha Inicio')}</label>
              <VortexInput
                type="date"
                value={groupLashersForm.periodStartDate}
                onChange={(val) => setGroupLashersForm((prev) => ({ ...prev, periodStartDate: val }))}
                size="sm"
              />
            </div>
            <div>
              <label className="text-xs font-semibold block mb-1">{t('Fecha Fin')}</label>
              <VortexInput
                type="date"
                value={groupLashersForm.periodEndDate}
                onChange={(val) => setGroupLashersForm((prev) => ({ ...prev, periodEndDate: val }))}
                size="sm"
              />
            </div>
          </div>

          <div className="p-3 rounded-lg bg-[var(--vtx-bgElevated)] text-xs">
            Recibos pendientes seleccionados: <strong>{groupLashersForm.receiptIds.length}</strong>
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="ghost" onClick={() => setIsGroupLashersModalOpen(false)}>
              
              {t('Cerrar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading || groupLashersForm.receiptIds.length === 0}>
              {actionLoading ? 'Agrupando...' : 'Procesar Agrupación'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* Modal: Compilar Layout Bancario de Dispersión */}
      <VortexModal
        tokens={tokens}
        isOpen={isNewLayoutModalOpen}
        onClose={() => setIsNewLayoutModalOpen(false)}
        title={t('Compilar Layout Bancario de Dispersión')}
        maxWidthClass="max-w-xl"
      >
        <form onSubmit={handleGenerateLayout} className="space-y-4">
          <div>
            <label className="text-xs font-semibold block mb-1">Institución Bancaria</label>
            <VortexSelect
              value={newLayoutForm.bankEntity}
              onChange={(val) => setNewLayoutForm((prev) => ({ ...prev, bankEntity: val }))}
              size="sm"
              options={[
                { value: 'BBVA', label: 'BBVA México (MultiCash / TXT)' },
                { value: 'SANTANDER', label: 'Santander (SPID / Enlace)' },
                { value: 'BANORTE', label: 'Banorte (BEM)' },
              ]}
            />
          </div>

          <div>
            <label className="text-xs font-semibold block mb-1">Tipo de Liquidación</label>
            <VortexSelect
              value={newLayoutForm.settlementType}
              onChange={(val) => setNewLayoutForm((prev) => ({ ...prev, settlementType: val }))}
              size="sm"
              options={[
                { value: 'SOCIOS', label: 'Liquidaciones a Socios y Permisionarios' },
                { value: 'AMARRADORES', label: 'Nómina y Maniobras de Amarradores' },
              ]}
            />
          </div>

          <div className="p-3 rounded-lg bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-xs text-[var(--vtx-semanticOkText)]">
            Se incluirán todas las liquidaciones en estado <strong>AUTORIZADA</strong> con cuenta CLABE bancaria válida.
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="ghost" onClick={() => setIsNewLayoutModalOpen(false)}>
              
              {t('Cerrar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={actionLoading} disabled={actionLoading}>
              {actionLoading ? 'Compilando...' : 'Generar Archivo'}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
