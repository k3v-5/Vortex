import { useState } from 'react';
import {
  ReeferUnitAssetDto,
  CreateReeferUnitAssetDto,
  ColdChainTripOrderDto,
  CreateColdChainTripOrderDto,
  ReeferTemperatureTelemetryDto,
  IngestReeferTelemetryDto,
  ReeferFuelVoucherAndEfficiencyDto,
  RegisterReeferFuelVoucherDto,
  PreCoolingInspectionCertificateDto,
  CreatePreCoolingInspectionCertificateDto,
  ReeferColdChainDashboardSummaryDto,
} from '../../types/modular-engine';

export type ReeferTabId = 'monitoring' | 'assets' | 'telemetry' | 'fuel' | 'precooling';

export function useReeferColdChainState() {
  const [activeTab, setActiveTab] = useState<ReeferTabId>('monitoring');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [summary, setSummary] = useState<ReeferColdChainDashboardSummaryDto | null>(null);
  const [trips, setTrips] = useState<ColdChainTripOrderDto[]>([]);
  const [assets, setAssets] = useState<ReeferUnitAssetDto[]>([]);
  const [telemetry, setTelemetry] = useState<ReeferTemperatureTelemetryDto[]>([]);
  const [fuelVouchers, setFuelVouchers] = useState<ReeferFuelVoucherAndEfficiencyDto[]>([]);
  const [preCoolings, setPreCoolings] = useState<PreCoolingInspectionCertificateDto[]>([]);

  const [isTripModalOpen, setIsTripModalOpen] = useState(false);
  const [isAssetModalOpen, setIsAssetModalOpen] = useState(false);
  const [isTelemetryModalOpen, setIsTelemetryModalOpen] = useState(false);
  const [isFuelModalOpen, setIsFuelModalOpen] = useState(false);
  const [isPreCoolModalOpen, setIsPreCoolModalOpen] = useState(false);

  const [newTrip, setNewTrip] = useState<CreateColdChainTripOrderDto>({
    assignmentOrderId: 0,
    assignmentOrderFolio: '',
    reeferUnitAssetId: 0,
    unitEconomicNumber: '',
    trailerEconomicNumber: '',
    operatorName: '',
    cargoType: 'CARNE_CONGELADA',
    temperatureZone: 'CONGELADO',
    targetSetPointCelsius: -18.0,
    minAllowedTemperatureCelsius: -22.0,
    maxAllowedTemperatureCelsius: -15.0,
    requiredReeferMode: 'CONTINUO',
    cargoLoadingTemperatureCelsius: -18.2,
    qualityObservationNotes: '',
  });

  const [newAsset, setNewAsset] = useState<CreateReeferUnitAssetDto>({
    equipmentCode: '',
    serialNumber: '',
    brand: 'THERMO_KING',
    model: '',
    modelYear: 2024,
    refrigerantType: '',
    supportedZonesCount: 0,
    engineHoursAccumulated: 0,
    assignedTrailerEconomicNumber: '',
    auxiliaryTankCapacityLiters: 0,
    telematicsModemImei: '',
    notes: '',
  });

  const [newTelemetry, setNewTelemetry] = useState<IngestReeferTelemetryDto>({
    coldChainTripOrderId: 0,
    reeferUnitAssetId: 0,
    telemetryTimestampUtc: new Date().toISOString(),
    latitude: 25.6866,
    longitude: -100.3161,
    setPointCelsius: -18.0,
    returnAirTempCelsius: -17.8,
    dischargeAirTempCelsius: -19.4,
    zone2TempCelsius: undefined,
    ambientTempCelsius: 32.5,
    operatingMode: 'COOL',
    engineSpeedMode: 'HIGH_SPEED',
    fuelLevelPercent: 0,
    batteryVoltage: 0,
    totalEngineHours: 0,
    isDoorOpen: false,
    isAlarmActive: false,
    activeAlarmCodes: '',
  });

  const [newFuelVoucher, setNewFuelVoucher] = useState<RegisterReeferFuelVoucherDto>({
    coldChainTripOrderId: 0,
    reeferEquipmentCode: '',
    trailerEconomicNumber: '',
    operatorName: '',
    initialEngineHours: 0,
    finalEngineHours: 0,
    loadedLiters: 0,
    fuelUnitPrice: 0,
    validatedBy: '',
    settlementResolutionNotes: '',
  });

  const [newPreCooling, setNewPreCooling] = useState<CreatePreCoolingInspectionCertificateDto>({
    trailerEconomicNumber: '',
    reeferEquipmentCode: '',
    inspectionYardLocation: '',
    ambientTemperatureCelsius: 30.0,
    initialBoxTemperatureCelsius: 0,
    targetPreCoolTemperatureCelsius: -18.0,
    finalPreCoolTemperatureCelsius: -18.3,
    preCoolingDurationMinutes: 80,
    areDoorSealsIntact: true,
    areAirChutesInstalledAndFunctional: true,
    isDrainCleanAndUnobstructed: true,
    isFloorGroovedForAirflow: true,
    isInspectionApproved: true,
    inspectorFullName: '',
    observations: '',
  });

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    summary,
    setSummary,
    trips,
    setTrips,
    assets,
    setAssets,
    telemetry,
    setTelemetry,
    fuelVouchers,
    setFuelVouchers,
    preCoolings,
    setPreCoolings,
    isTripModalOpen,
    setIsTripModalOpen,
    isAssetModalOpen,
    setIsAssetModalOpen,
    isTelemetryModalOpen,
    setIsTelemetryModalOpen,
    isFuelModalOpen,
    setIsFuelModalOpen,
    isPreCoolModalOpen,
    setIsPreCoolModalOpen,
    newTrip,
    setNewTrip,
    newAsset,
    setNewAsset,
    newTelemetry,
    setNewTelemetry,
    newFuelVoucher,
    setNewFuelVoucher,
    newPreCooling,
    setNewPreCooling,
  };
}
