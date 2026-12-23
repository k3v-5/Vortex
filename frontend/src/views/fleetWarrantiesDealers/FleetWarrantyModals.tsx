import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import type { FleetWarrantyState } from './useFleetWarrantyState';
import type { FleetWarrantyOperations } from './useFleetWarrantyOperations';

interface FleetWarrantyModalsProps {
  state: FleetWarrantyState;
  ops: FleetWarrantyOperations;
}

export const FleetWarrantyModals: React.FC<FleetWarrantyModalsProps> = ({ state, ops }) => {
  const { t } = useVortexI18n();
  const {
    showPolicyModal,
    setShowPolicyModal,
    policyForm,
    setPolicyForm,
    showClaimModal,
    setShowClaimModal,
    claimForm,
    setClaimForm,
    showSettleModal,
    setShowSettleModal,
    selectedClaimForSettle,
    settleForm,
    setSettleForm,
    showDealerModal,
    setShowDealerModal,
    dealerForm,
    setDealerForm,
  } = state;

  const {
    handleCreatePolicy,
    handleCreateClaim,
    handleSettleClaim,
    handleCreateDealer,
  } = ops;

  return (
    <>
      {/* 1. Modal Registro Póliza OEM */}
      <VortexModal
        isOpen={showPolicyModal}
        onClose={() => setShowPolicyModal(false)}
        title="Registrar Póliza de Garantía de Fábrica OEM"
      >
        <form onSubmit={handleCreatePolicy} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Folio Póliza OEM"
              required
              value={policyForm.policyFolio}
              onChange={(val) => setPolicyForm({ ...policyForm, policyFolio: val })}
              placeholder="POL-KW-2026-001"
            />
            <VortexSelect
              label="Fabricante OEM"
              value={policyForm.oemManufacturer}
              onChange={(val) => setPolicyForm({ ...policyForm, oemManufacturer: val })}
              options={[
                { value: 'KENWORTH', label: 'KENWORTH' },
                { value: 'FREIGHTLINER', label: 'FREIGHTLINER' },
                { value: 'INTERNATIONAL', label: 'INTERNATIONAL' },
                { value: 'VOLVO', label: 'VOLVO' },
                { value: 'UTILITY', label: 'UTILITY' },
                { value: 'GREAT_DANE', label: 'GREAT DANE' },
              ]}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexSelect
              label={t('Tipo de Equipo')}
              value={policyForm.equipmentType}
              onChange={(val) => setPolicyForm({ ...policyForm, equipmentType: val })}
              options={[
                { value: 'TRACTOCAMION', label: 'Tractocamión' },
                { value: 'REMOLQUE_CAJA', label: 'Remolque Caja Seca / Refrigerada' },
                { value: 'MOTOR', label: 'Motor / Tren Motriz' },
                { value: 'TRANSMISION', label: 'Transmisión Automatizada' },
              ]}
            />
            <VortexInput
              label="Nombre Cobertura"
              required
              value={policyForm.coverageName}
              onChange={(val) => setPolicyForm({ ...policyForm, coverageName: val })}
              placeholder={t('Garantía Extendida Motor PACCAR MX-13')}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Límite Kilómetros"
              type="number"
              required
              value={policyForm.maxKilometers}
              onChange={(val) => setPolicyForm({ ...policyForm, maxKilometers: parseInt(val) || 0 })}
            />
            <VortexInput
              label="Límite Horas Motor"
              type="number"
              required
              value={policyForm.maxEngineHours}
              onChange={(val) => setPolicyForm({ ...policyForm, maxEngineHours: parseInt(val) || 0 })}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label={t('Fecha Inicio')}
              type="date"
              required
              value={policyForm.startDateUtc}
              onChange={(val) => setPolicyForm({ ...policyForm, startDateUtc: val })}
            />
            <VortexInput
              label="Fecha Vencimiento"
              type="date"
              required
              value={policyForm.expirationDateUtc}
              onChange={(val) => setPolicyForm({ ...policyForm, expirationDateUtc: val })}
            />
          </div>

          <VortexTextarea
            label={t('Observaciones')}
            rows={2}
            value={policyForm.remarks}
            onChange={(val) => setPolicyForm({ ...policyForm, remarks: val })}
          />

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" size="sm" onClick={() => setShowPolicyModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              
              {t('Guardar Póliza')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* 2. Modal Registro Reclamo de Garantía */}
      <VortexModal
        isOpen={showClaimModal}
        onClose={() => setShowClaimModal(false)}
        title="Registrar Reclamo de Garantía de Fábrica"
      >
        <form onSubmit={handleCreateClaim} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Folio Reclamo"
              required
              value={claimForm.claimFolio}
              onChange={(val) => setClaimForm({ ...claimForm, claimFolio: val })}
              placeholder="CLM-2026-0015"
            />
            <VortexInput
              label={t('Unidad Económica')}
              required
              value={claimForm.unitNumber}
              onChange={(val) => setClaimForm({ ...claimForm, unitNumber: val })}
              placeholder="TR-108"
            />
          </div>

          <VortexInput
            label="Número de Serie (VIN - 17 Caracteres ISO 3779)"
            required
            maxLength={17}
            value={claimForm.vehicleVin}
            onChange={(val) => setClaimForm({ ...claimForm, vehicleVin: val.toUpperCase() })}
            placeholder="3AKJHHDR5LS982104"
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Odómetro (Km)"
              type="number"
              required
              value={claimForm.odometerKm}
              onChange={(val) => setClaimForm({ ...claimForm, odometerKm: parseInt(val) || 0 })}
            />
            <VortexInput
              label="Fecha Falla"
              type="date"
              required
              value={claimForm.failureDateUtc}
              onChange={(val) => setClaimForm({ ...claimForm, failureDateUtc: val })}
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Monto Refacciones MXN"
              type="number"
              step="0.01"
              required
              value={claimForm.claimedPartsAmountMxn}
              onChange={(val) => setClaimForm({ ...claimForm, claimedPartsAmountMxn: parseFloat(val) || 0 })}
            />
            <VortexInput
              label="Monto Mano de Obra MXN"
              type="number"
              step="0.01"
              required
              value={claimForm.claimedLaborAmountMxn}
              onChange={(val) => setClaimForm({ ...claimForm, claimedLaborAmountMxn: parseFloat(val) || 0 })}
            />
          </div>

          <VortexTextarea
            label="Diagnóstico Técnico Detallado"
            rows={3}
            required
            value={claimForm.technicalDiagnosis}
            onChange={(val) => setClaimForm({ ...claimForm, technicalDiagnosis: val })}
            placeholder={t('Descripción del código de falla ECM/SPN, pruebas de compresión o análisis del técnico de taller...')}
          />

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" size="sm" onClick={() => setShowClaimModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Enviar Reclamo a OEM
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* 3. Modal Dictaminar Reclamo */}
      <VortexModal
        isOpen={showSettleModal}
        onClose={() => setShowSettleModal(false)}
        title={`Dictaminar Reclamo: ${selectedClaimForSettle?.claimFolio || ''}`}
      >
        <form onSubmit={handleSettleClaim} className="space-y-4">
          <VortexSelect
            label="Resolución del Fabricante OEM"
            value={settleForm.status}
            onChange={(val) => setSettleForm({ ...settleForm, status: val })}
            options={[
              { value: 'APPROVED_CREDITED', label: 'Aprobado y Acreditado (Nota de Crédito OEM)' },
              { value: 'REJECTED', label: 'Rechazado por OEM (Falla por Desgaste Normal o Mal Uso)' },
              { value: 'APPEALED', label: 'En Proceso de Apelación Técnica' },
            ]}
          />

          <VortexInput
            label="Monto Aprobado y Acreditado MXN"
            type="number"
            step="0.01"
            required
            value={settleForm.approvedAmountMxn}
            onChange={(val) => setSettleForm({ ...settleForm, approvedAmountMxn: parseFloat(val) || 0 })}
          />

          <VortexTextarea
            label="Notas del Dictamen y No. Nota de Crédito"
            rows={3}
            value={settleForm.approvalRejectionNotes || ''}
            onChange={(val) => setSettleForm({ ...settleForm, approvalRejectionNotes: val })}
            placeholder="Número de nota de crédito emitida por Kenworth/Freightliner o justificación técnica del dictamen..."
          />

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" size="sm" onClick={() => setShowSettleModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              
              {t('Guardar Dictamen')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* 4. Modal Registrar Concesionario */}
      <VortexModal
        isOpen={showDealerModal}
        onClose={() => setShowDealerModal(false)}
        title="Registrar Concesionario / Distribuidor Autorizado"
      >
        <form onSubmit={handleCreateDealer} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Código Concesionario"
              required
              value={dealerForm.dealerCode}
              onChange={(val) => setDealerForm({ ...dealerForm, dealerCode: val })}
              placeholder="DLR-KW-NL01"
            />
            <VortexSelect
              label="Marca OEM"
              value={dealerForm.brandOem}
              onChange={(val) => setDealerForm({ ...dealerForm, brandOem: val })}
              options={[
                { value: 'KENWORTH_MEXICANA', label: 'Kenworth Mexicana' },
                { value: 'DAIMLER_FREIGHTLINER', label: 'Daimler Freightliner' },
                { value: 'NAVISTAR_INTERNATIONAL', label: 'Navistar International' },
                { value: 'VOLVO_MACK', label: 'Volvo Trucks / Mack' },
                { value: 'UTILITY_TRAILERS', label: 'Utility Trailers' },
                { value: 'GREAT_DANE', label: 'Great Dane Trailers' },
              ]}
            />
          </div>

          <VortexInput
            label={t('Nombre Comercial')}
            required
            value={dealerForm.tradeName}
            onChange={(val) => setDealerForm({ ...dealerForm, tradeName: val })}
            placeholder="Kenworth Monterrey Matriz"
          />

          <VortexInput
            label={t('Razón Social')}
            required
            value={dealerForm.legalBusinessName}
            onChange={(val) => setDealerForm({ ...dealerForm, legalBusinessName: val })}
            placeholder="Tractocamiones Kenworth de Monterrey S.A. de C.V."
          />

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label={t('Ciudad')}
              required
              value={dealerForm.city}
              onChange={(val) => setDealerForm({ ...dealerForm, city: val })}
              placeholder="Apodaca"
            />
            <VortexInput
              label={t('Estado')}
              required
              value={dealerForm.stateProvince}
              onChange={(val) => setDealerForm({ ...dealerForm, stateProvince: val })}
              placeholder="Nuevo León"
            />
          </div>

          <div className="grid grid-cols-2 gap-3">
            <VortexInput
              label="Teléfono Emergencia 24/7"
              required
              value={dealerForm.emergencyPhone247}
              onChange={(val) => setDealerForm({ ...dealerForm, emergencyPhone247: val })}
              placeholder="+52-81-8386-0000"
            />
            <VortexInput
              label="Correo de Garantías"
              type="email"
              required
              value={dealerForm.warrantyEmail}
              onChange={(val) => setDealerForm({ ...dealerForm, warrantyEmail: val })}
              placeholder="garantias@agencia.com"
            />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" size="sm" onClick={() => setShowDealerModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" size="sm" type="submit">
              Guardar Concesionario
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
