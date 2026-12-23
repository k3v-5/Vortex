export interface CommercialAgreementsAndPricingViewProps {
  companyId?: number;
}

export interface QuoteFormState {
  customerId: number;
  customerName: string;
  contactName: string;
  contactEmail: string;
  contactPhone: string;
  validityDays: number;
  originAddress: string;
  destinationAddress: string;
  estimatedDistanceKm: number;
  vehicleType: string;
  cargoDescription: string;
  cargoWeightTons: number;
  baseRateAmount: number;
  fuelSurchargeAmount: number;
  tollsAmount: number;
  manueversAmount: number;
  insuranceFeeAmount: number;
  currency: string;
}

export interface SimulationFormState {
  totalKmRoundTrip: number;
  emptyKmPercent: number;
  dieselCostPerLiter: number;
  fuelEfficiencyKmPerLiter: number;
  estimatedTollsCost: number;
  driverWagesEstimated: number;
  targetProfitMarginPercentage: number;
}

export interface AgreementFormState {
  customerId: number;
  customerName: string;
  agreementName: string;
  agreementType: string;
  startDateUtc: string;
  endDateUtc: string;
  currency: string;
  fuelSurchargeBasePercentage: number;
  tollsIncluded: boolean;
  manueversIncluded: boolean;
  minimumMonthlyBillingAmount: number;
  paymentCreditTermsDays: string;
}

export interface RouteFormState {
  routeCode: string;
  originCity: string;
  originState: string;
  destinationCity: string;
  destinationState: string;
  distanceKm: number;
  vehicleType: string;
  agreedBaseRate: number;
  ratePerKm: number;
  emptyKmRate: number;
  loadingHoursFree: number;
  unloadingHoursFree: number;
  demurrageRatePerHour: number;
}

export interface ApprovalFormState {
  approvalLevel: string;
  approverUser: string;
  decision: string;
  decisionNotes: string;
}

export interface EmailFormState {
  recipientEmail: string;
  subject: string;
  bodyNote: string;
}
