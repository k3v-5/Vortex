import { useState } from 'react';
import { api } from '../../api/client';
import {
  CreateIndustrialFormulaRequest,
  CreateProductionBatchMixRequest,
  ConfirmMixPreparationRequest,
  CreateProductKitMasterRequest,
  CreateWarrantyCardCgiRequest,
  GenerateReorderRequisitionsRequest,
} from '../../types/modular-engine';

export function useIndustrialFormulasWarehouseOperations(
  selectedCompanyId: number,
  onOperationSuccess: () => void
) {
  const [actionLoading, setActionLoading] = useState<boolean>(false);
  const [actionFeedback, setActionFeedback] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const [showFormulaModal, setShowFormulaModal] = useState<boolean>(false);
  const [showMixModal, setShowMixModal] = useState<boolean>(false);
  const [showConfirmMixModal, setShowConfirmMixModal] = useState<boolean>(false);
  const [showKitModal, setShowKitModal] = useState<boolean>(false);
  const [showCgiModal, setShowCgiModal] = useState<boolean>(false);

  const [formulaForm, setFormulaForm] = useState<CreateIndustrialFormulaRequest>({
    code: '',
    name: '',
    outputProductId: 0,
    outputProductName: '',
    quantity: 0,
    measurementUnitId: 0,
    measurementUnitCode: '',
    totalWeightKg: 0,
    details: [
      {
        ingredientProductId: 0,
        ingredientCode: '',
        ingredientName: '',
        requiredQuantity: 0,
        unitPrice: 0,
        measurementUnitId: 0,
        measurementUnitCode: '',
        conversionFactor: 1,
        scrapTolerancePercentage: 0,
      },
    ],
  });

  const [mixForm, setMixForm] = useState<CreateProductionBatchMixRequest>({
    formulaId: 0,
    targetProductId: 0,
    targetProductName: '',
    warehouseId: 0,
    warehouseName: '',
    scheduledQuantity: 0,
    measurementUnitId: 0,
    measurementUnitName: '',
    preparationDate: new Date().toISOString().split('T')[0],
    responsibleUserId: 0,
    responsibleUserName: '',
  });

  const [confirmForm, setConfirmForm] = useState<ConfirmMixPreparationRequest>({
    confirmedQuantity: 0,
    comments: '',
    supervisorAuthorizationCode: '',
  });
  const [confirmMixId, setConfirmMixId] = useState<number>(1);

  const [kitForm, setKitForm] = useState<CreateProductKitMasterRequest>({
    kitCode: '',
    name: '',
    description: '',
    items: [
      {
        productId: 0,
        productCode: '',
        productName: '',
        quantity: 0,
        measurementUnitId: 0,
        measurementUnitCode: '',
        unitCost: 0,
        isRequired: true,
      },
    ],
  });

  const [cgiForm, setCgiForm] = useState<CreateWarrantyCardCgiRequest>({
    cardNumber: '',
    activationDate: new Date().toISOString().split('T')[0],
    associatedProductId: 0,
    associatedProductCode: '',
    associatedProductName: '',
    supplierOrVendor: '',
    comments: '',
  });

  const handleCreateFormula = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!formulaForm.code || !formulaForm.name) {
      setActionFeedback({ message: 'Ingrese el código y nombre de la fórmula.', type: 'error' });
      return;
    }
    try {
      setActionLoading(true);
      setActionFeedback(null);
      await api.industrialFormulasWarehouse.createFormula(formulaForm, selectedCompanyId);
      setActionFeedback({ message: 'Fórmula maestra de producción guardada exitosamente.', type: 'success' });
      setShowFormulaModal(false);
      setFormulaForm({
        code: '',
        name: '',
        outputProductId: 1,
        outputProductName: '',
        quantity: 0,
        measurementUnitId: 0,
        measurementUnitCode: '',
        totalWeightKg: 0,
        details: [],
      });
      onOperationSuccess();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al guardar la fórmula.';
      setActionFeedback({ message: msg, type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleCreateMix = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!mixForm.formulaId || mixForm.scheduledQuantity <= 0) {
      setActionFeedback({ message: 'Seleccione una fórmula válida y cantidad mayor a cero.', type: 'error' });
      return;
    }
    try {
      setActionLoading(true);
      setActionFeedback(null);
      await api.industrialFormulasWarehouse.createBatchMix(mixForm, selectedCompanyId);
      setActionFeedback({ message: 'Lote de revoltura programado exitosamente.', type: 'success' });
      setShowMixModal(false);
      onOperationSuccess();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al programar lote de mezcla.';
      setActionFeedback({ message: msg, type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleConfirmMix = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      setActionFeedback(null);
      await api.industrialFormulasWarehouse.confirmBatchMix(confirmMixId, confirmForm);
      setActionFeedback({ message: 'Lote de revoltura confirmado y finalizado.', type: 'success' });
      setShowConfirmMixModal(false);
      onOperationSuccess();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al confirmar lote de mezcla.';
      setActionFeedback({ message: msg, type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleCreateKit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!kitForm.kitCode || !kitForm.name) {
      setActionFeedback({ message: 'Ingrese código y nombre para el kit.', type: 'error' });
      return;
    }
    try {
      setActionLoading(true);
      setActionFeedback(null);
      await api.industrialFormulasWarehouse.createKit(kitForm, selectedCompanyId);
      setActionFeedback({ message: 'Kit maestro registrado exitosamente.', type: 'success' });
      setShowKitModal(false);
      setKitForm({
        kitCode: '',
        name: '',
        description: '',
        items: [],
      });
      onOperationSuccess();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al crear kit.';
      setActionFeedback({ message: msg, type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleCreateCgi = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!cgiForm.cardNumber) {
      setActionFeedback({ message: 'Ingrese el número de certificado CGI.', type: 'error' });
      return;
    }
    try {
      setActionLoading(true);
      setActionFeedback(null);
      await api.industrialFormulasWarehouse.createCgiCard(cgiForm, selectedCompanyId);
      setActionFeedback({ message: 'Certificado CGI activado con vigencia calculada.', type: 'success' });
      setShowCgiModal(false);
      setCgiForm({
        cardNumber: '',
        activationDate: new Date().toISOString().split('T')[0],
        associatedProductId: 1,
        associatedProductCode: '',
        associatedProductName: '',
        supplierOrVendor: '',
        comments: '',
      });
      onOperationSuccess();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar tarjeta CGI.';
      setActionFeedback({ message: msg, type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleGenerateAutoRequisition = async () => {
    try {
      setActionLoading(true);
      setActionFeedback(null);
      const req: GenerateReorderRequisitionsRequest = { warehouseId: 1 };
      const res = await api.industrialFormulasWarehouse.generateReorderRequisitions(req, selectedCompanyId);
      setActionFeedback({
        message: `Requisición generada: ${res.generatedRequisitionFolio}. Total de productos atendidos: ${res.totalProductsReplenished}.`,
        type: 'success',
      });
      onOperationSuccess();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al generar requisiciones automáticas.';
      setActionFeedback({ message: msg, type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  return {
    actionLoading,
    actionFeedback,
    setActionFeedback,
    showFormulaModal,
    setShowFormulaModal,
    showMixModal,
    setShowMixModal,
    showConfirmMixModal,
    setShowConfirmMixModal,
    showKitModal,
    setShowKitModal,
    showCgiModal,
    setShowCgiModal,
    formulaForm,
    setFormulaForm,
    mixForm,
    setMixForm,
    confirmForm,
    setConfirmForm,
    confirmMixId,
    setConfirmMixId,
    kitForm,
    setKitForm,
    cgiForm,
    setCgiForm,
    handleCreateFormula,
    handleCreateMix,
    handleConfirmMix,
    handleCreateKit,
    handleCreateCgi,
    handleGenerateAutoRequisition,
  };
}
