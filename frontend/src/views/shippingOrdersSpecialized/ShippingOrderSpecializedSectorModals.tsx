import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton,
  useVortexTheme,
 useVortexI18n, } from '../../components/vortex';
import {
  customsOfficeOptions,
  customsRegimeOptions,
  tankerTypeOptions,
} from './shippingOrderSpecializedConstants';
import type { ShippingOrderSpecializedState } from './useShippingOrderSpecializedState';

export interface ShippingOrderSpecializedSectorModalsProps {
  state: ShippingOrderSpecializedState;
  onSaveCofepris: () => Promise<void>;
  onSaveInternational: () => Promise<void>;
  onSaveTanker: () => Promise<void>;
}

export const ShippingOrderSpecializedSectorModals: React.FC<ShippingOrderSpecializedSectorModalsProps> = ({
  state,
  onSaveCofepris,
  onSaveInternational,
  onSaveTanker,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const {
    // COFEPRIS
    isCofeprisModalOpen,
    setIsCofeprisModalOpen,
    selectedProductForSatellite,
    sanitaryRegNumber,
    setSanitaryRegNumber,
    batchNumber,
    setBatchNumber,
    expirationDate,
    setExpirationDate,
    tempMin,
    setTempMin,
    tempMax,
    setTempMax,
    pharmaForm,
    setPharmaForm,
    issuingLab,
    setIssuingLab,
    requiresArmedEscort,
    setRequiresArmedEscort,
    // International
    isInternationalModalOpen,
    setIsInternationalModalOpen,
    customsDeclarationNumber,
    setCustomsDeclarationNumber,
    customsOfficeCode,
    setCustomsOfficeCode,
    customsRegimeCode,
    setCustomsRegimeCode,
    customsValueUsd,
    setCustomsValueUsd,
    usManifestUuid,
    setUsManifestUuid,
    // Tanker
    isTankerModalOpen,
    setIsTankerModalOpen,
    tankerType,
    setTankerType,
    vaporPressure,
    setVaporPressure,
    washFolio,
    setWashFolio,
    washDate,
    setWashDate,
    washingStation,
    setWashingStation,
    domeSeal,
    setDomeSeal,
    dischargeSeal,
    setDischargeSeal,
    isFoodGrade,
    setIsFoodGrade,
    loading,
  } = state;

  return (
    <>
      {/* COFEPRIS Modal */}
      <VortexModal
        isOpen={isCofeprisModalOpen}
        onClose={() => setIsCofeprisModalOpen(false)}
        title={t('Certificación Sanitaria del Sector COFEPRIS')}
      >
        <div style={{ display: 'flex', flexDirection: 'column', gap: 14, padding: '8px 0' }}>
          <VortexInput
            label="Producto Seleccionado"
            readOnly
            value={selectedProductForSatellite?.productName || ''}
          />

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 12 }}>
            <VortexInput
              label="Registro Sanitario COFEPRIS *"
              value={sanitaryRegNumber}
              onChange={(val) => setSanitaryRegNumber(val)}
              placeholder="045M2023 SSA"
            />
            <VortexInput
              label="Número de Lote *"
              value={batchNumber}
              onChange={(val) => setBatchNumber(val)}
              placeholder="LOT-2026-X99"
            />
          </div>

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr 1fr', gap: 12 }}>
            <VortexInput
              label="Caducidad *"
              type="date"
              value={expirationDate}
              onChange={(val) => setExpirationDate(val)}
            />
            <VortexInput
              label="Temp Mín (°C)"
              type="number"
              value={tempMin}
              onChange={(val) => setTempMin(parseFloat(val) || 0)}
            />
            <VortexInput
              label="Temp Máx (°C)"
              type="number"
              value={tempMax}
              onChange={(val) => setTempMax(parseFloat(val) || 0)}
            />
          </div>

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 12 }}>
            <VortexInput
              label="Forma Farmacéutica"
              value={pharmaForm}
              onChange={(val) => setPharmaForm(val)}
              placeholder="Solución inyectable, Cápsulas..."
            />
            <VortexInput
              label="Laboratorio Emisor"
              value={issuingLab}
              onChange={(val) => setIssuingLab(val)}
              placeholder="Laboratorios Farmacéuticos Nacionales"
            />
          </div>

          <VortexCheckbox
            label="Requiere Custodia Armada en Tránsito (Medicamentos de Alta Especialidad)"
            checked={requiresArmedEscort}
            onChange={(checked) => setRequiresArmedEscort(checked)}
          />

          <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8, marginTop: 12 }}>
            <VortexButton variant="secondary" size="md" onClick={() => setIsCofeprisModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              size="md"
              onClick={onSaveCofepris}
              loading={loading} disabled={loading || !sanitaryRegNumber || !batchNumber}
            >
              Guardar COFEPRIS
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      {/* International Customs/IMMEX Modal */}
      <VortexModal
        isOpen={isInternationalModalOpen}
        onClose={() => setIsInternationalModalOpen(false)}
        title={t('Mercancía Internacional y Tránsito Aduanal (In-Bond / IMMEX)')}
      >
        <div style={{ display: 'flex', flexDirection: 'column', gap: 14, padding: '8px 0' }}>
          <div>
            <VortexInput
              label="Pedimento Aduanal (15 dígitos SAT) *"
              maxLength={15}
              value={customsDeclarationNumber}
              onChange={(val) => setCustomsDeclarationNumber(val)}
              placeholder="262439871004561"
            />
            <span style={{ fontSize: 11, color: tokens.textMuted }}>
              Formato: 2 dígitos año (26) + 2 dígitos aduana (24) + 4 dígitos patente (3987) + 7 consecutivos (1004561)
            </span>
          </div>

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 12 }}>
            <VortexSelect
              label="Aduana de Despacho"
              value={customsOfficeCode}
              options={customsOfficeOptions}
              onChange={(val) => setCustomsOfficeCode(String(val))}
            />
            <VortexSelect
              label="Régimen Aduanero"
              value={customsRegimeCode}
              options={customsRegimeOptions}
              onChange={(val) => setCustomsRegimeCode(String(val))}
            />
          </div>

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 12 }}>
            <VortexInput
              label="Valor en Aduana (USD) *"
              type="number"
              value={customsValueUsd}
              onChange={(val) => setCustomsValueUsd(parseFloat(val) || 0)}
            />
            <VortexInput
              label="UUID Manifiesto ACE / FAST"
              value={usManifestUuid}
              onChange={(val) => setUsManifestUuid(val)}
            />
          </div>

          <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8, marginTop: 12 }}>
            <VortexButton variant="secondary" size="md" onClick={() => setIsInternationalModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              size="md"
              onClick={onSaveInternational}
              loading={loading} disabled={loading || !customsDeclarationNumber}
            >
              Registrar Tránsito Aduanal
            </VortexButton>
          </div>
        </div>
      </VortexModal>

      {/* Tanker/Pipa Modal */}
      <VortexModal
        isOpen={isTankerModalOpen}
        onClose={() => setIsTankerModalOpen(false)}
        title={t('Especificaciones de Cisterna, Pipa y Certificado de Lavado')}
      >
        <div style={{ display: 'flex', flexDirection: 'column', gap: 14, padding: '8px 0' }}>
          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 12 }}>
            <VortexSelect
              label="Tipo de Cisterna *"
              value={tankerType}
              options={tankerTypeOptions}
              onChange={(val) => setTankerType(String(val))}
            />
            <VortexInput
              label="Presión de Vapor (PSI)"
              type="number"
              step="0.1"
              value={vaporPressure}
              onChange={(val) => setVaporPressure(parseFloat(val) || 0)}
            />
          </div>

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr 1fr', gap: 12 }}>
            <VortexInput
              label="Folio Certificado de Lavado *"
              value={washFolio}
              onChange={(val) => setWashFolio(val)}
              placeholder="LAV-2026-9081"
            />
            <VortexInput
              label="Fecha Certificado Lavado *"
              type="date"
              value={washDate}
              onChange={(val) => setWashDate(val)}
            />
            <VortexInput
              label="Estación de Lavado Autorizada *"
              value={washingStation}
              onChange={(val) => setWashingStation(val)}
              placeholder={t('Estación de Lavado y Desgasificado Monterrey')}
            />
          </div>

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 12 }}>
            <VortexInput
              label="Sello de Seguridad Domo Superior"
              value={domeSeal}
              onChange={(val) => setDomeSeal(val)}
              placeholder="SEAL-DOM-9901"
            />
            <VortexInput
              label="Sello Válvula de Descarga"
              value={dischargeSeal}
              onChange={(val) => setDischargeSeal(val)}
              placeholder="SEAL-VAL-4412"
            />
          </div>

          <VortexCheckbox
            label="Certificación de Grado Alimenticio Vigente (Inocuidad alimentaria)"
            checked={isFoodGrade}
            onChange={(checked) => setIsFoodGrade(checked)}
          />

          <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8, marginTop: 12 }}>
            <VortexButton variant="secondary" size="md" onClick={() => setIsTankerModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              size="md"
              onClick={onSaveTanker}
              loading={loading} disabled={loading || !washFolio || !washingStation}
            >
              Guardar Datos de Pipa
            </VortexButton>
          </div>
        </div>
      </VortexModal>
    </>
  );
};
