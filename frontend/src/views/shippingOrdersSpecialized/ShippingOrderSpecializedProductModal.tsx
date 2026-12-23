import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { cargoSectorOptions, packagingTypeOptions } from './shippingOrderSpecializedConstants';
import type { ShippingOrderSpecializedState } from './useShippingOrderSpecializedState';

export interface ShippingOrderSpecializedProductModalProps {
  state: ShippingOrderSpecializedState;
  onAddProduct: () => Promise<void>;
}

export const ShippingOrderSpecializedProductModal: React.FC<ShippingOrderSpecializedProductModalProps> = ({
  state,
  onAddProduct,
}) => {
  const { t } = useVortexI18n();
  const {
    isAddProductOpen,
    setIsAddProductOpen,
    newProductName,
    setNewProductName,
    newSatCode,
    setNewSatCode,
    newTariffFraction,
    setNewTariffFraction,
    newQuantity,
    setNewQuantity,
    newUnitOfMeasure,
    setNewUnitOfMeasure,
    newGrossWeight,
    setNewGrossWeight,
    newPackagingType,
    setNewPackagingType,
    newCargoSector,
    setNewCargoSector,
    newIsHazardous,
    setNewIsHazardous,
    newHazardousCode,
    setNewHazardousCode,
    loading,
  } = state;

  return (
    <VortexModal
      isOpen={isAddProductOpen}
      onClose={() => setIsAddProductOpen(false)}
      title={t('Agregar Mercancía o Producto al Pedido')}
    >
      <div style={{ display: 'flex', flexDirection: 'column', gap: 14, padding: '8px 0' }}>
        <VortexInput
          label="Descripción de la Mercancía *"
          value={newProductName}
          onChange={(val) => setNewProductName(val)}
          placeholder={t('Ej. Vacunas Recombinantes VHB en Frascos Ámpula')}
        />

        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 12 }}>
          <VortexInput
            label="Clave ProdServ SAT *"
            value={newSatCode}
            onChange={(val) => setNewSatCode(val)}
            placeholder="24101600"
          />
          <VortexInput
            label="Fracción Arancelaria"
            value={newTariffFraction}
            onChange={(val) => setNewTariffFraction(val)}
            placeholder="3002.20.01"
          />
        </div>

        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr 1fr', gap: 12 }}>
          <VortexInput
            label="Cantidad *"
            type="number"
            value={newQuantity}
            onChange={(val) => setNewQuantity(parseFloat(val) || 0)}
          />
          <VortexInput
            label={t('Unidad SAT')}
            value={newUnitOfMeasure}
            onChange={(val) => setNewUnitOfMeasure(val)}
          />
          <VortexInput
            label="Peso Bruto (kg) *"
            type="number"
            value={newGrossWeight}
            onChange={(val) => setNewGrossWeight(parseFloat(val) || 0)}
          />
        </div>

        <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 12 }}>
          <VortexSelect
            label="Sector Especializado *"
            value={newCargoSector}
            options={cargoSectorOptions}
            onChange={(val) => setNewCargoSector(String(val))}
          />
          <VortexSelect
            label="Embalaje"
            value={newPackagingType}
            options={packagingTypeOptions}
            onChange={(val) => setNewPackagingType(String(val))}
          />
        </div>

        <VortexCheckbox
          label="Es Material Peligroso (HAZMAT)"
          checked={newIsHazardous}
          onChange={(checked) => setNewIsHazardous(checked)}
        />

        {newIsHazardous && (
          <VortexInput
            label="Clave Material Peligroso SAT *"
            value={newHazardousCode}
            onChange={(val) => setNewHazardousCode(val)}
            placeholder={t('Ej. 1993 (Líquidos inflamables, N.E.P.)')}
          />
        )}

        <div style={{ display: 'flex', justifyContent: 'flex-end', gap: 8, marginTop: 12 }}>
          <VortexButton variant="secondary" size="md" onClick={() => setIsAddProductOpen(false)}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="md"
            onClick={onAddProduct}
            loading={loading} disabled={loading || !newProductName}
          >
            Registrar Producto
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
