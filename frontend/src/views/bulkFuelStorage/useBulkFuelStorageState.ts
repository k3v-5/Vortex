import { useState } from 'react';
import {
  BulkFuelStorageTankDto,
  CreateBulkFuelStorageTankRequest,
  BulkFuelReceptionDto,
  CreateBulkFuelReceptionRequest,
  FuelDispensaryPumpDto,
  CreateFuelDispensaryPumpRequest,
  CalibrateDispensaryPumpRequest,
  YardFuelDispensationDto,
  CreateYardFuelDispensationRequest,
  BulkFuelTransferDto,
  CreateBulkFuelTransferRequest,
  ConfirmBulkFuelTransferRequest,
  VeederRootAnnex30ReconciliationDto,
  ExecuteAnnex30ReconciliationRequest,
  BulkFuelStorageKpisDto,
} from '../../types/modular-engine';

export type BulkFuelTab = 'tanks' | 'receptions' | 'pumps' | 'dispensations' | 'transfers' | 'annex30';

export function useBulkFuelStorageState() {
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);
  const [activeTab, setActiveTab] = useState<BulkFuelTab>('tanks');

  const [kpis, setKpis] = useState<BulkFuelStorageKpisDto>({
    totalTanksCount: 0,
    totalStorageCapacityLiters: 0,
    totalCurrentVolumeLiters: 0,
    storageOccupancyPercentage: 0,
    activePumpsCount: 0,
    totalDispensedMonthLiters: 0,
    totalReceivedMonthLiters: 0,
    criticalLowLevelTanksCount: 0,
    annex30DiscrepancyAlarmsCount: 0,
    averageInventoryVariancePercentage: 0,
  });

  const [tanks, setTanks] = useState<BulkFuelStorageTankDto[]>([]);
  const [selectedTank, setSelectedTank] = useState<BulkFuelStorageTankDto | null>(null);
  const [receptions, setReceptions] = useState<BulkFuelReceptionDto[]>([]);
  const [pumps, setPumps] = useState<FuelDispensaryPumpDto[]>([]);
  const [selectedPump, setSelectedPump] = useState<FuelDispensaryPumpDto | null>(null);
  const [dispensations, setDispensations] = useState<YardFuelDispensationDto[]>([]);
  const [transfers, setTransfers] = useState<BulkFuelTransferDto[]>([]);
  const [selectedTransfer, setSelectedTransfer] = useState<BulkFuelTransferDto | null>(null);
  const [reconciliations, setReconciliations] = useState<VeederRootAnnex30ReconciliationDto[]>([]);

  const [showCreateTankModal, setShowCreateTankModal] = useState<boolean>(false);
  const [showSyncProbeModal, setShowSyncProbeModal] = useState<boolean>(false);
  const [showCreateReceptionModal, setShowCreateReceptionModal] = useState<boolean>(false);
  const [showCreatePumpModal, setShowCreatePumpModal] = useState<boolean>(false);
  const [showCalibratePumpModal, setShowCalibratePumpModal] = useState<boolean>(false);
  const [showCreateDispensationModal, setShowCreateDispensationModal] = useState<boolean>(false);
  const [showCreateTransferModal, setShowCreateTransferModal] = useState<boolean>(false);
  const [showConfirmTransferModal, setShowConfirmTransferModal] = useState<boolean>(false);
  const [showExecuteReconciliationModal, setShowExecuteReconciliationModal] = useState<boolean>(false);

  const [tankForm, setTankForm] = useState<CreateBulkFuelStorageTankRequest>({
    tankCode: '',
    tankName: '',
    yardLocation: '',
    fuelType: 'Diesel UBA',
    nominalCapacityLiters: 60000,
    safeOperationalCapacityLiters: 57000,
    currentVolumeLiters: 30000,
    currentWaterLevelMm: 1.0,
    currentTemperatureCelsius: 16.5,
    criticalLowLevelThresholdLiters: 12000,
    highLevelAlarmThresholdLiters: 54000,
    hasVeederRootTelemetryProbe: true,
    telemetryProbeModel: 'TLS-450 Plus',
    telemetryProbeSerialNumber: '',
    aforoCertificateFolio: '',
  });

  const [probeForm, setProbeForm] = useState({
    probeVolumeLiters: 0,
    waterLevelMm: 0,
    temperatureCelsius: 0,
  });

  const [receptionForm, setReceptionForm] = useState<CreateBulkFuelReceptionRequest>({
    storageTankId: 0,
    vendorId: 0,
    vendorName: '',
    vendorRfc: '',
    remisionFolio: '',
    supplierInvoiceUuid: '',
    invoicedLiters: 0,
    invoicedUnitPriceMxn: 0,
    carrierTruckPlates: '',
    pipaEconomicNumber: '',
    pipaDriverName: '',
    grossWeightKg: 0,
    tareWeightKg: 0,
    probeVolumeBeforeDischargeLiters: 0,
    probeVolumeAfterDischargeLiters: 0,
    dischargeTemperatureCelsius: 0,
    measuredWaterMm: 0,
  });

  const [pumpForm, setPumpForm] = useState<CreateFuelDispensaryPumpRequest>({
    storageTankId: 0,
    dispensaryCode: '',
    dispensaryName: '',
    brandModel: '',
    pumpSerialNumber: '',
    initialMechanicalTotalizerLiters: 0,
    initialElectronicTotalizerLiters: 0,
    flowRateLitersPerMinute: 0,
    calibrationCertificateFolio: '',
    volumetricErrorPercentage: 0,
    calibrationLeadSealFolio: '',
  });

  const [calibrationForm, setCalibrationForm] = useState<CalibrateDispensaryPumpRequest>({
    dispensaryPumpId: 0,
    mechanicalTotalizerReading: 0,
    electronicTotalizerReading: 0,
    proverMeasuredErrorPercentage: 0,
    calibrationCertificateFolio: '',
    newLeadSealFolio: '',
    verifierTechnicianName: '',
  });

  const [dispensationForm, setDispensationForm] = useState<CreateYardFuelDispensationRequest>({
    storageTankId: 0,
    dispensaryPumpId: 0,
    tractorId: 0,
    tractorCode: '',
    tractorLicensePlate: '',
    operatorId: 0,
    operatorName: '',
    rfidTagOrVoucherCode: '',
    workOrderOrTripFolio: '',
    litersToDispense: 500,
    odometerKm: 0,
    engineHours: 0,
  });

  const [transferForm, setTransferForm] = useState<CreateBulkFuelTransferRequest>({
    sourceTankId: 0,
    targetTankId: 0,
    transferredLitersSent: 10000,
    sourceTemperatureCelsius: 16.0,
    transportVehiclePlate: '',
    driverName: '',
    authorizedBy: '',
  });

  const [confirmTransferForm, setConfirmTransferForm] = useState<ConfirmBulkFuelTransferRequest>({
    transferId: 0,
    transferredLitersReceived: 0,
    targetTemperatureCelsius: 16.0,
    confirmedBy: '',
    notes: '',
  });

  const [reconciliationForm, setReconciliationForm] = useState<ExecuteAnnex30ReconciliationRequest>({
    storageTankId: 0,
    reconciliationDate: new Date().toISOString().substring(0, 10),
    physicalVeederRootClosingLiters: 0,
    averageTemperatureCelsius: 16.0,
    auditorComments: '',
  });

  return {
    loading, setLoading,
    error, setError,
    successMsg, setSuccessMsg,
    activeTab, setActiveTab,
    kpis, setKpis,
    tanks, setTanks,
    selectedTank, setSelectedTank,
    receptions, setReceptions,
    pumps, setPumps,
    selectedPump, setSelectedPump,
    dispensations, setDispensations,
    transfers, setTransfers,
    selectedTransfer, setSelectedTransfer,
    reconciliations, setReconciliations,
    showCreateTankModal, setShowCreateTankModal,
    showSyncProbeModal, setShowSyncProbeModal,
    showCreateReceptionModal, setShowCreateReceptionModal,
    showCreatePumpModal, setShowCreatePumpModal,
    showCalibratePumpModal, setShowCalibratePumpModal,
    showCreateDispensationModal, setShowCreateDispensationModal,
    showCreateTransferModal, setShowCreateTransferModal,
    showConfirmTransferModal, setShowConfirmTransferModal,
    showExecuteReconciliationModal, setShowExecuteReconciliationModal,
    tankForm, setTankForm,
    probeForm, setProbeForm,
    receptionForm, setReceptionForm,
    pumpForm, setPumpForm,
    calibrationForm, setCalibrationForm,
    dispensationForm, setDispensationForm,
    transferForm, setTransferForm,
    confirmTransferForm, setConfirmTransferForm,
    reconciliationForm, setReconciliationForm,
  };
}

export type BulkFuelStorageState = ReturnType<typeof useBulkFuelStorageState>;
