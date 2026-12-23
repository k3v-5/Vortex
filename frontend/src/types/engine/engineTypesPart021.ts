// Vortex ERP - Modular Engine Types Part 21
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface VehicleTireTpmsSensorTelemetryDto {
  id: number;
  companyId: number;
  sensorMacAddress: string;
  unitId: number;
  unitEconomicNumber: string;
  tireAssetId?: number;
  tireCode?: string;
  positionCode: string;
  currentPressurePsi: number;
  currentTemperatureCelsius: number;
  batteryPercentage: number;
  isRapidLeakDetected: boolean;
  telemetryTimestampUtc: string;
  alertStatus: 'NORMAL' | 'BAJA_PRESION_LEVE' | 'BAJA_PRESION_CRITICA' | 'SOBRECALENTAMIENTO' | 'FUGA_RAPIDA' | 'SOBREPRESION' | string;
  requiresDispatchLockout: boolean;
}

export interface IngestVehicleTpmsTelemetryRequest {
  sensorMacAddress: string;
  unitId: number;
  unitEconomicNumber: string;
  tireAssetId?: number;
  positionCode: string;
  currentPressurePsi: number;
  currentTemperatureCelsius: number;
  batteryPercentage: number;
  isRapidLeakDetected: boolean;
}

export interface VehicleTireManagementSummaryDto {
  totalActiveTiresCount: number;
  tiresMountedCount: number;
  tiresInStockYardCount: number;
  tiresInRetreadProcessCount: number;
  criticalWearTiresCount: number;
  warningWearTiresCount: number;
  activeTpmsAlertsCount: number;
  unitsLockedByTpmsCount: number;
  fleetAverageTreadDepthMm: number;
  fleetAverageCostPerKm: number;
}

export interface TripAdvanceRequestDto {
  id: number;
  companyId: number;
  advanceFolio: string;
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  operatorEmployeeId: number;
  operatorName: string;
  unitEconomicNumber: string;
  routeName: string;
  requestDateUtc: string;
  currency: string;
  exchangeRate: number;
  tollCashAmount: number;
  emergencyFuelAmount: number;
  mealsAndLodgingAmount: number;
  minorManeuversAmount: number;
  mechanicalTireRepairAmount: number;
  cityTransitPermitsAmount: number;
  totalRequestedAmount: number;
  totalAuthorizedAmount: number;
  totalDisbursedAmount: number;
  totalVouchedAmount: number;
  balanceDifferenceAmount: number;
  status: 'SOLICITADO' | 'AUTORIZACION_PARCIAL' | 'AUTORIZADO' | 'DISPERSADO_PAGADO' | 'EN_COMPROBACION' | 'COMPROBADO_CUADRADO' | 'RECHAZADO' | 'CANCELADO' | string;
  requiresDualAuthorization: boolean;
  firstAuthorizedBy?: string;
  firstAuthorizedAtUtc?: string;
  secondAuthorizedBy?: string;
  secondAuthorizedAtUtc?: string;
  rejectionReason?: string;
  observations?: string;
}

export interface CreateTripAdvanceRequestDto {
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  operatorEmployeeId: number;
  operatorName: string;
  unitEconomicNumber: string;
  routeName: string;
  currency: string;
  exchangeRate: number;
  tollCashAmount: number;
  emergencyFuelAmount: number;
  mealsAndLodgingAmount: number;
  minorManeuversAmount: number;
  mechanicalTireRepairAmount: number;
  cityTransitPermitsAmount: number;
  observations?: string;
}

export interface AuthorizeTripAdvanceRequestDto {
  authorizedAmount: number;
  authorizedBy: string;
  comments?: string;
}

export interface TripAdvancePresetRateDto {
  id: number;
  companyId: number;
  presetCode: string;
  routeOrigin: string;
  routeDestination: string;
  vehicleConfiguration: string;
  isLoadedTrip: boolean;
  suggestedTollsCash: number;
  suggestedEmergencyFuel: number;
  suggestedMealsAndLodging: number;
  suggestedManeuversAndScale: number;
  suggestedMiscellaneous: number;
  totalSuggestedAmount: number;
  status: string;
  notes?: string;
}

export interface CreateTripAdvancePresetRateDto {
  presetCode: string;
  routeOrigin: string;
  routeDestination: string;
  vehicleConfiguration: string;
  isLoadedTrip: boolean;
  suggestedTollsCash: number;
  suggestedEmergencyFuel: number;
  suggestedMealsAndLodging: number;
  suggestedManeuversAndScale: number;
  suggestedMiscellaneous: number;
  notes?: string;
}

export interface ElectronicDisbursementDto {
  id: number;
  companyId: number;
  tripAdvanceRequestId: number;
  disbursementFolio: string;
  disbursementMethod: 'TARJETA_VIATICOS' | 'MONEDERO_ELECTRONICO' | 'SPEI_TRANSFER' | 'EFECTIVO_CAJA' | string;
  providerOrBankName: string;
  recipientClabeOrCard: string;
  disbursedAmount: number;
  currency: string;
  transactionTrackingFolio?: string;
  disbursedAtUtc: string;
  disbursedBy: string;
  disbursementStatus: string;
}

export interface RegisterElectronicDisbursementDto {
  tripAdvanceRequestId: number;
  disbursementMethod: string;
  providerOrBankName: string;
  recipientClabeOrCard: string;
  disbursedAmount: number;
  currency: string;
  transactionTrackingFolio?: string;
  disbursedBy: string;
}

export interface TripExpenseVoucherExpenseDto {
  id: number;
  companyId: number;
  tripAdvanceRequestId: number;
  expenseCategory: 'ALIMENTOS' | 'HOSPEDAJE' | 'COMBUSTIBLE_RUTA' | 'CASETAS_EFECTIVO' | 'BASCULA_PATIO' | 'MANIOBRAS_CARGA' | 'REPARACION_LLANTA_PONCHADURA' | 'PERMISO_TRANSITO_LOCAL' | 'GASTOS_MENORES_DIVERSOS' | string;
  isFiscalCfdi: boolean;
  cfdiUuid?: string;
  vendorRfc?: string;
  vendorBusinessName?: string;
  invoiceFolio?: string;
  expenseDateUtc: string;
  subtotalAmount: number;
  vatAmount: number;
  iepsAmount: number;
  retentionAmount: number;
  totalAmount: number;
  currency: string;
  exchangeRate: number;
  isDeductible: boolean;
  nonDeductibleReason?: string;
  isFacilidadesAdministrativasRmf: boolean;
  attachmentFileName?: string;
  attachmentUrl?: string;
  notes?: string;
  reviewStatus: 'PENDIENTE_REVISION' | 'APROBADO_AUDITORIA' | 'OBJETADO_RECHAZADO' | string;
  reviewedBy?: string;
  reviewedAtUtc?: string;
  objectionReason?: string;
}

export interface RegisterExpenseVoucherDto {
  tripAdvanceRequestId: number;
  expenseCategory: string;
  isFiscalCfdi: boolean;
  cfdiUuid?: string;
  vendorRfc?: string;
  vendorBusinessName?: string;
  invoiceFolio?: string;
  expenseDateUtc: string;
  subtotalAmount: number;
  vatAmount: number;
  iepsAmount: number;
  retentionAmount: number;
  totalAmount: number;
  currency: string;
  exchangeRate: number;
  isFacilidadesAdministrativasRmf: boolean;
  attachmentFileName?: string;
  attachmentUrl?: string;
  notes?: string;
}

export interface ReviewExpenseVoucherDto {
  reviewStatus: string;
  reviewedBy: string;
  objectionReason?: string;
}

export interface AdvanceLiquidationBalanceDto {
  id: number;
  companyId: number;
  tripAdvanceRequestId: number;
  assignmentOrderId: number;
  operatorEmployeeId: number;
  operatorName: string;
  disbursedAdvanceTotal: number;
  fiscalVouchedTotal: number;
  nonFiscalVouchedTotal: number;
  totalVouchedAmount: number;
  netBalanceDifference: number;
  balanceResolutionType: 'SQUARE_BALANCED' | 'OPERATOR_DEBT_TO_COMPANY' | 'COMPANY_DEBT_TO_OPERATOR' | string;
  settlementAction: 'SALDADO_EXACTO' | 'DESCUENTO_NOMINA' | 'DEVOLUCION_EFECTIVO_CAJA' | 'REEMBOLSO_LIQUIDACION' | string;
  settledAtUtc?: string;
  settledBy?: string;
  status: string;
  settlementNotes?: string;
}
