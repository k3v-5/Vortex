import { useState } from 'react';
import { api } from '../../api/client';
import {
  CreateVehicleCargoInsurancePolicyDto,
  CreateAccidentSiniestroRecordDto,
  CreateCargoDamageClaimRecordDto,
  RegisterAdjusterAssessmentDto,
  RegisterIndemnificationRecoveryDto,
} from '../../types/modular-engine';

interface UseCargoInsuranceOperationsParams {
  selectedCompanyId: number;
  loadData: () => Promise<void>;
  setLoading: (loading: boolean) => void;
  setError: (error: string | null) => void;
  setSuccessMessage: (msg: string | null) => void;
}

export const useCargoInsuranceOperations = ({
  selectedCompanyId,
  loadData,
  setLoading,
  setError,
  setSuccessMessage,
}: UseCargoInsuranceOperationsParams) => {
  const [isPolicyModalOpen, setIsPolicyModalOpen] = useState(false);
  const [isSiniestroModalOpen, setIsSiniestroModalOpen] = useState(false);
  const [isAssessmentModalOpen, setIsAssessmentModalOpen] = useState(false);
  const [isClaimModalOpen, setIsClaimModalOpen] = useState(false);
  const [isRecoveryModalOpen, setIsRecoveryModalOpen] = useState(false);

  const [selectedSiniestroId, setSelectedSiniestroId] = useState<number | null>(null);

  const [newPolicy, setNewPolicy] = useState<CreateVehicleCargoInsurancePolicyDto>({
    policyFolio: '',
    insuranceCarrierName: '',
    policyType: 'VEHICULO_AMPLIA',
    unitEconomicNumber: '',
    trailerEconomicNumber: '',
    policyStartUtc: new Date().toISOString().split('T')[0],
    policyExpirationUtc: new Date(Date.now() + 365 * 86400000).toISOString().split('T')[0],
    insuredSumAmount: 0,
    deductiveMaterialDamagePercent: 0,
    deductiveTotalTheftPercent: 0,
    deductiveCargoPercent: 0,
    annualPremiumAmount: 0,
    currency: 'MXN',
    contactPhoneEmergency: '',
    agentBrokerName: '',
    notes: '',
  });

  const [newSiniestro, setNewSiniestro] = useState<CreateAccidentSiniestroRecordDto>({
    insuranceReportNumber: '',
    unitEconomicNumber: '',
    trailerEconomicNumber: '',
    operatorName: '',
    incidentDateUtc: new Date().toISOString(),
    highwayLocationDescription: '',
    siniestroType: 'COLISION',
    siniestroSeverity: 'MODERADO',
    hasInjuries: false,
    injuredPersonsCount: 0,
    hasFatalities: false,
    fatalitiesCount: 0,
    isCompanyAtFault: false,
    requiresCraneTowTruck: false,
    towYardLocation: '',
    driverDeclarationStatement: '',
    legalRepresentativeAssigned: '',
    notes: '',
  });

  const [newAssessment, setNewAssessment] = useState<RegisterAdjusterAssessmentDto>({
    accidentSiniestroRecordId: 0,
    adjusterFullName: '',
    insuranceCompanyName: '',
    adjusterLicenseNumber: '',
    adjusterContactPhone: '',
    responsibilityVerdict: '',
    tractorDamageVerdict: '',
    trailerDamageVerdict: 'SIN_DANO',
    cargoDamageVerdict: 'SIN_DANO',
    estimatedTractorRepairCost: 0,
    estimatedTrailerRepairCost: 0,
    estimatedCargoLossCost: 0,
    estimatedThirdPartyDamageCost: 0,
    deductiblePayableAmount: 0,
    assignedWorkshopName: '',
    settlementAgreementNumber: '',
    assessmentNotes: '',
  });

  const [newClaim, setNewClaim] = useState<CreateCargoDamageClaimRecordDto>({
    assignmentOrderId: 0,
    assignmentOrderFolio: '',
    customerId: 0,
    customerBusinessName: '',
    goodsDescription: '',
    serialOrVinNumber: '',
    damageOrigin: '',
    damageExternalPart: '',
    damageType: '',
    damageSeverity: '',
    claimedDamageAmount: 0,
    isOperatorNegligent: false,
    operatorMonthlySalary: 0,
    resolutionNotes: '',
  });

  const [newRecovery, setNewRecovery] = useState<RegisterIndemnificationRecoveryDto>({
    accidentSiniestroRecordId: 0,
    insuranceCarrierName: '',
    paymentConcept: '',
    indemnifiedGrossAmount: 0,
    deductibleSubtractedAmount: 0,
    currency: 'MXN',
    paymentMethod: 'TRANSFERENCIA_SPEI',
    bankReferenceTrackingNumber: '',
    bankAccountId: 0,
    notes: '',
  });

  const handleOpenAssessmentModal = (siniestroId: number) => {
    setSelectedSiniestroId(siniestroId);
    setNewAssessment((prev) => ({ ...prev, accidentSiniestroRecordId: siniestroId }));
    setIsAssessmentModalOpen(true);
  };

  const handleCreatePolicy = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      setLoading(true);
      await api.createVehicleCargoInsurancePolicy(newPolicy, selectedCompanyId);
      setSuccessMessage('Póliza de seguro registrada y validada exitosamente.');
      setIsPolicyModalOpen(false);
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar la póliza de seguro.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateSiniestro = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      setLoading(true);
      await api.createAccidentSiniestroRecord(newSiniestro, selectedCompanyId);
      setSuccessMessage('Siniestro vial reportado exitosamente con folio de cabina.');
      setIsSiniestroModalOpen(false);
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar el siniestro vial.');
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterAssessment = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      setLoading(true);
      await api.registerAdjusterAssessment(newAssessment, selectedCompanyId);
      setSuccessMessage('Dictamen pericial y valuación de ajustador registrados con éxito.');
      setIsAssessmentModalOpen(false);
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar el dictamen del ajustador.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateClaim = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      setLoading(true);
      await api.createCargoDamageClaim(newClaim, selectedCompanyId);
      setSuccessMessage('Reclamación de daño a carga registrada con distribución de deducible (LFT Art. 110 aplicada).');
      setIsClaimModalOpen(false);
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al crear la reclamación de carga.');
    } finally {
      setLoading(false);
    }
  };

  const handleResolveClaim = async (claimId: number) => {
    try {
      setLoading(true);
      await api.resolveCargoDamageClaim(
        claimId,
        'INDEMNIZADO_ASEGURADORA',
        'Finiquito convenido con aseguradora y cliente por indemnización directa.',
        selectedCompanyId
      );
      setSuccessMessage('Reclamación de carga finiquitada y cerrada con éxito.');
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al resolver la reclamación.');
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterRecovery = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      setLoading(true);
      await api.registerInsuranceIndemnificationRecovery(newRecovery, selectedCompanyId);
      setSuccessMessage('Indemnización bancaria registrada y conciliada en tesorería.');
      setIsRecoveryModalOpen(false);
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar la indemnización.');
    } finally {
      setLoading(false);
    }
  };

  return {
    isPolicyModalOpen,
    setIsPolicyModalOpen,
    isSiniestroModalOpen,
    setIsSiniestroModalOpen,
    isAssessmentModalOpen,
    setIsAssessmentModalOpen,
    isClaimModalOpen,
    setIsClaimModalOpen,
    isRecoveryModalOpen,
    setIsRecoveryModalOpen,
    selectedSiniestroId,
    newPolicy,
    setNewPolicy,
    newSiniestro,
    setNewSiniestro,
    newAssessment,
    setNewAssessment,
    newClaim,
    setNewClaim,
    newRecovery,
    setNewRecovery,
    handleOpenAssessmentModal,
    handleCreatePolicy,
    handleCreateSiniestro,
    handleRegisterAssessment,
    handleCreateClaim,
    handleResolveClaim,
    handleRegisterRecovery,
  };
};
