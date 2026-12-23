import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  CreateOperatorSalaryCategoryRequest,
  CreateAlimonyPensionOrderRequest,
} from '../../types/modular-engine';

interface ImssCategoryAndAlimonyModalsProps {
  isCategoryModalOpen: boolean;
  setIsCategoryModalOpen: (open: boolean) => void;
  categoryForm: CreateOperatorSalaryCategoryRequest;
  setCategoryForm: React.Dispatch<React.SetStateAction<CreateOperatorSalaryCategoryRequest>>;
  handleCreateCategory: (e: React.FormEvent) => void;

  isAlimonyModalOpen: boolean;
  setIsAlimonyModalOpen: (open: boolean) => void;
  alimonyForm: CreateAlimonyPensionOrderRequest;
  setAlimonyForm: React.Dispatch<React.SetStateAction<CreateAlimonyPensionOrderRequest>>;
  handleCreateAlimony: (e: React.FormEvent) => void;
}

export function ImssCategoryAndAlimonyModals({
  isCategoryModalOpen,
  setIsCategoryModalOpen,
  categoryForm,
  setCategoryForm,
  handleCreateCategory,
  isAlimonyModalOpen,
  setIsAlimonyModalOpen,
  alimonyForm,
  setAlimonyForm,
  handleCreateAlimony,
}: ImssCategoryAndAlimonyModalsProps) {
  const { t } = useVortexI18n();
  return (
    <>
      {isCategoryModalOpen && (
        <VortexModal
          isOpen={isCategoryModalOpen}
          onClose={() => setIsCategoryModalOpen(false)}
          title="Nueva Categoría Salarial y Tabulador de Operador"
        >
          <form onSubmit={handleCreateCategory} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Código de Categoría</label>
                <VortexInput
                  required
                  value={categoryForm.categoryCode}
                  onChange={(val) => setCategoryForm({ ...categoryForm, categoryCode: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Nombre Descriptivo')}</label>
                <VortexInput
                  required
                  value={categoryForm.categoryName}
                  onChange={(val) => setCategoryForm({ ...categoryForm, categoryName: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Tipo de Viaje</label>
                <VortexSelect
                  value={categoryForm.tripType}
                  onChange={(val) => setCategoryForm({ ...categoryForm, tripType: String(val) })}
                  options={[
                    { value: 'SENCILLO', label: 'Sencillo Troncal' },
                    { value: 'FULL_DOBLE', label: 'Full Doble Articulado' },
                    { value: 'LOCAL', label: 'Local / Patio' },
                    { value: 'INTERNACIONAL', label: 'Internacional Binacional' },
                  ]}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Sueldo Diario Base ($)</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(categoryForm.baseDailySalary)}
                  onChange={(val) => setCategoryForm({ ...categoryForm, baseDailySalary: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Bono Rendimiento (%)</label>
                <VortexInput
                  type="number"
                  step="0.1"
                  required
                  value={String(categoryForm.performanceBonusPercentage)}
                  onChange={(val) => setCategoryForm({ ...categoryForm, performanceBonusPercentage: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={() => setIsCategoryModalOpen(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Guardar Tabulador
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isAlimonyModalOpen && (
        <VortexModal
          isOpen={isAlimonyModalOpen}
          onClose={() => setIsAlimonyModalOpen(false)}
          title="Registrar Mandato Judicial de Pensión Alimenticia"
        >
          <form onSubmit={handleCreateAlimony} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Número de Expediente / Oficio</label>
                <VortexInput
                  required
                  value={alimonyForm.courtFileNumber}
                  onChange={(val) => setAlimonyForm({ ...alimonyForm, courtFileNumber: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Juzgado de lo Familiar</label>
                <VortexInput
                  required
                  value={alimonyForm.judicialAuthority}
                  onChange={(val) => setAlimonyForm({ ...alimonyForm, judicialAuthority: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Trabajador Demandado</label>
                <VortexInput
                  required
                  value={alimonyForm.employeeFullName}
                  onChange={(val) => setAlimonyForm({ ...alimonyForm, employeeFullName: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Beneficiaria(o)</label>
                <VortexInput
                  required
                  value={alimonyForm.beneficiaryName}
                  onChange={(val) => setAlimonyForm({ ...alimonyForm, beneficiaryName: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Método de Retención</label>
                <VortexSelect
                  value={alimonyForm.pensionCalculationType}
                  onChange={(val) => setAlimonyForm({ ...alimonyForm, pensionCalculationType: String(val) })}
                  options={[
                    { value: 'PORCENTAJE_PERCEPCIONES_NETAS', label: 'Porcentaje sobre Percepciones Netas' },
                    { value: 'PORCENTAJE_TOTAL_BRUTO', label: 'Porcentaje sobre Percepciones Brutas' },
                    { value: 'IMPORTE_FIJO_PERIODICO', label: 'Importe Fijo Periódico ($)' },
                  ]}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Porcentaje o Monto ($)</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(alimonyForm.percentageOrAmount)}
                  onChange={(val) => setAlimonyForm({ ...alimonyForm, percentageOrAmount: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Banco de Dispersión</label>
                <VortexInput
                  value={alimonyForm.beneficiaryBank ?? ''}
                  onChange={(val) => setAlimonyForm({ ...alimonyForm, beneficiaryBank: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('CLABE Interbancaria (18 dígitos)')}</label>
                <VortexInput
                  maxLength={18}
                  value={alimonyForm.beneficiaryClabe ?? ''}
                  onChange={(val) => setAlimonyForm({ ...alimonyForm, beneficiaryClabe: val })}
                />
              </div>
            </div>

            <div className="pt-2">
              <VortexCheckbox
                checked={alimonyForm.appliesToBonuses}
                onChange={(checked) => setAlimonyForm({ ...alimonyForm, appliesToBonuses: checked })}
                label="Aplica retención sobre percepciones extraordinarias (Aguinaldo, Utilidades PTU y Bonos)"
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={() => setIsAlimonyModalOpen(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Guardar Mandato Judicial
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
}
