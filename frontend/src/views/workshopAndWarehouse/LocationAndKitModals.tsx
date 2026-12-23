import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { Layers } from 'lucide-react';
import type { WorkshopAndWarehouseFormsReturn } from './useWorkshopAndWarehouseForms';

interface LocationAndKitModalsProps {
  forms: WorkshopAndWarehouseFormsReturn;
  onCreateLocation: (e: React.FormEvent) => void;
  onCreateProduct: (e: React.FormEvent) => void;
  onCreateKit: (e: React.FormEvent) => void;
}

export const LocationAndKitModals: React.FC<LocationAndKitModalsProps> = ({
  forms,
  onCreateLocation,
  onCreateProduct,
  onCreateKit,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={forms.showLocationModal}
        title={t('Crear Ubicación en Bodega de Almacén')}
        onClose={() => forms.setShowLocationModal(false)}
      >
        <form onSubmit={onCreateLocation} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Código Bodega *"
              required
              placeholder={t('Ej. BOD-CENTRAL')}
              value={forms.locationForm.warehouseCode}
              onChange={(val) =>
                forms.setLocationForm({ ...forms.locationForm, warehouseCode: val })
              }
            />
            <VortexInput
              label="Nombre Bodega *"
              required
              placeholder={t('Ej. Almacén Central de Refacciones')}
              value={forms.locationForm.warehouseName}
              onChange={(val) =>
                forms.setLocationForm({ ...forms.locationForm, warehouseName: val })
              }
            />
          </div>

          <div className="grid grid-cols-4 gap-4">
            <VortexInput
              label="Pasillo *"
              required
              value={forms.locationForm.aisle}
              onChange={(val) => forms.setLocationForm({ ...forms.locationForm, aisle: val })}
            />
            <VortexInput
              label="Rack *"
              required
              value={forms.locationForm.rack}
              onChange={(val) => forms.setLocationForm({ ...forms.locationForm, rack: val })}
            />
            <VortexInput
              label="Nivel *"
              required
              value={forms.locationForm.shelf}
              onChange={(val) => forms.setLocationForm({ ...forms.locationForm, shelf: val })}
            />
            <VortexInput
              label="Gaveta *"
              required
              value={forms.locationForm.bin}
              onChange={(val) => forms.setLocationForm({ ...forms.locationForm, bin: val })}
            />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => forms.setShowLocationModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Ubicación
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={forms.showProductModal}
        title={t('Dar de Alta Refacción en Catálogo')}
        onClose={() => forms.setShowProductModal(false)}
      >
        <form onSubmit={onCreateProduct} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Clave / Código *"
              required
              placeholder={t('Ej. BALAT-DEL-01')}
              value={forms.productForm.partCode}
              onChange={(val) =>
                forms.setProductForm({ ...forms.productForm, partCode: val })
              }
            />
            <VortexInput
              label="Marca / Fabricante *"
              required
              placeholder={t('Ej. Bendix')}
              value={forms.productForm.brandName}
              onChange={(val) =>
                forms.setProductForm({ ...forms.productForm, brandName: val })
              }
            />
          </div>

          <VortexInput
            label="Descripción de la Refacción *"
            required
            placeholder={t('Ej. Juego de Balatas Delanteras Bendix')}
            value={forms.productForm.partName}
            onChange={(val) =>
              forms.setProductForm({ ...forms.productForm, partName: val })
            }
          />

          <div className="grid grid-cols-3 gap-4">
            <VortexInput
              label="ProdServ SAT *"
              required
              value={forms.productForm.satProductServiceCode}
              onChange={(val) =>
                forms.setProductForm({ ...forms.productForm, satProductServiceCode: val })
              }
            />
            <VortexInput
              type="number"
              step="1"
              label="Stock Inicial *"
              required
              value={forms.productForm.currentStock}
              onChange={(val) =>
                forms.setProductForm({
                  ...forms.productForm,
                  currentStock: parseFloat(val) || 0,
                })
              }
            />
            <VortexInput
              type="number"
              step="0.01"
              label="Costo Unitario ($) *"
              required
              value={forms.productForm.unitCost}
              onChange={(val) =>
                forms.setProductForm({
                  ...forms.productForm,
                  unitCost: parseFloat(val) || 0,
                })
              }
            />
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => forms.setShowProductModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Refacción
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={forms.showKitModal}
        title={t('Crear Kit Preconfigurado de Mantenimiento')}
        onClose={() => forms.setShowKitModal(false)}
      >
        <form onSubmit={onCreateKit} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Clave Kit *"
              required
              placeholder="Ej. KIT-AFIN-01"
              value={forms.kitForm.kitCode}
              onChange={(val) => forms.setKitForm({ ...forms.kitForm, kitCode: val })}
            />
            <VortexSelect
              label="Tipo de Servicio *"
              value={forms.kitForm.maintenanceServiceType}
              onChange={(val) =>
                forms.setKitForm({ ...forms.kitForm, maintenanceServiceType: val })
              }
              options={[
                { value: 'AfinacionMayor', label: 'Afinación Mayor' },
                { value: 'FrenosTracto', label: 'Frenos de Tracto' },
                { value: 'Suspension', label: 'Suspensión' },
                { value: 'ServicioLubricacion', label: 'Servicio de Lubricación' },
              ]}
            />
          </div>

          <VortexInput
            label="Nombre del Kit *"
            required
            placeholder={t('Ej. Kit Afinación Mayor Motores Cummins ISX')}
            value={forms.kitForm.kitName}
            onChange={(val) => forms.setKitForm({ ...forms.kitForm, kitName: val })}
          />

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              type="number"
              step="0.5"
              label="Horas Hombre Estimadas *"
              required
              value={forms.kitForm.estimatedLaborHours}
              onChange={(val) =>
                forms.setKitForm({
                  ...forms.kitForm,
                  estimatedLaborHours: parseFloat(val) || 1,
                })
              }
            />
            <VortexInput
              type="number"
              step="100"
              label="Costo Estándar ($) *"
              required
              value={forms.kitForm.standardKitCost}
              onChange={(val) =>
                forms.setKitForm({
                  ...forms.kitForm,
                  standardKitCost: parseFloat(val) || 0,
                })
              }
            />
          </div>

          <VortexTextarea
            label="Resumen de Refacciones Incluidas *"
            required
            rows={2}
            placeholder={t('Filtros de aceite, diesel, aire, refrigerante y anticongelante...')}
            value={forms.kitForm.includedItemsSummary}
            onChange={(val) =>
              forms.setKitForm({ ...forms.kitForm, includedItemsSummary: val })
            }
          />

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => forms.setShowKitModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" icon={Layers}>
              Crear Kit
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
