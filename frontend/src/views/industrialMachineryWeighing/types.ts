export type IndustrialMachineryTabId =
  | 'ventas_bascula'
  | 'pedidos_recoleccion'
  | 'maquinaria_pesada'
  | 'cruces_ferri'
  | 'relleno_sanitario'
  | 'regulacion_cofepris';

export interface IndustrialMachineryWeighingCollectionViewProps {
  companyId?: number;
}

export interface TicketFormState {
  ticketFolio: string;
  weighingType: string;
  grossWeightKg: string;
  tareWeightKg: string;
  pricePerTon: string;
  clientBusinessName: string;
  vehiclePlates: string;
  driverName: string;
  productName: string;
  notes: string;
}

export interface CollectionFormState {
  collectionFolio: string;
  clientId: string;
  clientName: string;
  scheduledDate: string;
  collectionAddress: string;
  routeOrder: string;
  estimatedWeightKg: string;
  agreedAmount: string;
  assignedVehiclePlates: string;
  driverName: string;
  observation: string;
}

export interface MachineryFormState {
  economicNumber: string;
  machineryType: string;
  brand: string;
  model: string;
  modelYear: string;
  serialVinNumber: string;
  currentHourMeter: string;
  operatingCapacityTons: string;
  assignedBaseLocation: string;
  hourlyRentalRate: string;
  notes: string;
}

export interface FerryFormState {
  crossingFolio: string;
  ferryShippingLine: string;
  routePath: string;
  vesselName: string;
  departureScheduledUtc: string;
  tractorPlates: string;
  trailerPlates: string;
  crossingFareAmount: string;
  bookingConfirmationCode: string;
  driverName: string;
}

export interface LandfillFormState {
  economicNumber: string;
  vehiclePlates: string;
  environmentalPermitNumber: string;
  landfillFacilityName: string;
  authorizedVolumeCapacityM3: string;
  maxGrossPayloadTons: string;
  permitExpirationDate: string;
  authorizedWasteCategory: string;
}

export interface CofeprisFormState {
  shippingOrderId: string;
  sectorCofeprisCode: string;
  sectorDescription: string;
  activeIngredientName: string;
  chemicalFormalName: string;
  sanitaryRegistrationFolio: string;
  vucemImportPermitFolio: string;
  casChemicalAbstractNumber: string;
  requiresColdChainMonitoring: boolean;
  targetTemperatureCelsius: string;
  maxTemperatureToleranceCelsius: string;
}
