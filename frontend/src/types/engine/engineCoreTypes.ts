// Vortex ERP - Modular Engine Core Types & Enums
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface LookupColumnDefinition {
  field: string;
  header: string;
  width?: number | string;
}

export interface LookupMetadata {
  key: string;
  title: string;
  columns: LookupColumnDefinition[];
}

export interface LookupItem {
  id: string;
  code?: string;
  description: string;
  additionalData: Record<string, unknown>;
}

export interface LookupProps {
  lookupKey: string;
  value?: string;
  companyId?: number;
  placeholder?: string;
  disabled?: boolean;
  onSelect: (selected: LookupItem | null) => void;
}

export type ColumnDataType = 'string' | 'number' | 'currency' | 'date' | 'boolean' | 'badge';

export interface BrowserColumn {
  field: string;
  header: string;
  dataType?: ColumnDataType;
  format?: string;
  sortable?: boolean;
  alignment?: 'left' | 'center' | 'right';
  render?: (row: Record<string, unknown>) => unknown;
}

export type FilterControlType = 'text' | 'date' | 'date-range' | 'select' | 'lookup';

export interface BrowserFilter {
  field: string;
  label: string;
  type: FilterControlType;
  lookupKey?: string;
  options?: Array<{ label: string; value: unknown }>;
  defaultValue?: unknown;
}

export interface BrowserMetadata {
  key: string;
  title: string;
  columns: BrowserColumn[];
  filters: BrowserFilter[];
  allowExport?: boolean;
}

export interface BrowserQueryParams {
  browserKey: string;
  pageIndex: number;
  pageSize: number;
  sortColumn?: string;
  sortDescending?: boolean;
  companyId?: number;
  filters: Record<string, unknown>;
}

export interface PagedResult<T> {
  items: T[];
  pageIndex: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface FormFieldDefinition {
  name: string;
  label: string;
  type: 'text' | 'number' | 'textarea' | 'checkbox' | 'select' | 'lookup' | 'date';
  required?: boolean;
  lookupKey?: string;
  options?: Array<{ label: string; value: unknown }>;
  placeholder?: string;
  readOnly?: boolean;
}

export interface CrudScreenDefinition<T = Record<string, unknown>> {
  entityKey: string;
  screenKey?: string;
  title: string;
  browserKey: string;
  fields: FormFieldDefinition[];
  apiEndpoint: string;
  validate?: (data: T) => Record<string, string> | null;
}

export enum TripDispatchStatusEnum {
  PendienteDocumentacion = 1,
  ListoParaDespacho = 2,
  DespachadoEnRuta = 3,
  RetenidoEnCaseta = 4,
  Cancelado = 5
}

export enum DispatchDocumentTypeEnum {
  CartaPorteFiscal = 1,
  PolizaSeguroMercancia = 2,
  LicenciaFederalOperador = 3,
  InspeccionFisicoMecanica = 4,
  ChecklistSalidaPatio = 5,
  PedimentoAduanal = 6,
  HojaSeguridadMaterialPeligroso = 7
}

export enum YardDepartureTypeEnum {
  SalidaNormalDespachada = 1,
  SalidaExpressPatio = 2,
  SalidaVacioReposicion = 3,
  SalidaPruebaTaller = 4
}

export enum RouteCategory {
  Highway = 1,
  UrbanShuttle = 2,
  IndustrialStaff = 3,
  DedicatedClient = 4,
}

export enum RouteBillingType {
  PerKilometer = 1,
  PerTrip = 2,
  PerPassenger = 3,
  FlatRateCircuits = 4,
}

export enum RouteExecutionStatus {
  InTransit = 1,
  CompletedNormal = 2,
  CompletedWithDeviation = 3,
  TruncatedEmergency = 4,
}

export enum YardAccessType {
  Entry = 1,
  Exit = 2,
}

export enum YardVehicleType {
  Tractor = 1,
  Trailer = 2,
  Dolly = 3,
  LoadedCombo = 4,
  StraightTruck = 4,
  HostlerShuntTruck = 5,
  HostlerMule = 5,
}

export enum YardMovementStatus {
  Requested = 1,
  Assigned = 2,
  InProgress = 3,
  Completed = 4,
  CancelledInFalse = 5,
  FalseMovement = 5,
}

export enum YardParkingSlotStatus {
  Available = 1,
  Occupied = 2,
  Reserved = 3,
  BlockedMaintenance = 4,
}

export enum InspectionComponentCategory {
  Brakes = 1,
  Steering = 2,
  Suspension = 3,
  FifthWheelCoupling = 4,
  TiresAndWheels = 5,
  LightingAndElectrical = 6,
  FrameAndBody = 7,
  AirSystemLeaks = 8,
  SafetyEquipment = 9
}

export enum InspectionDefectSeverity {
  None = 0,
  MinorTypeB = 1,
  CriticalTypeA = 2
}

export enum InspectionOverallResult {
  Passed = 1,
  PassedWithObservations = 2,
  OutOfServiceRejected = 3
}

export enum MaintenanceType {
  Preventivo = 1,
  Correctivo = 2,
  Predictivo = 3,
  EmergenciaRuta = 4
}

export enum WorkshopTaskStatus {
  Pendiente = 1,
  EnProceso = 2,
  Pausado = 3,
  Terminado = 4,
  Cancelado = 5
}

export enum ExternalWorkOrderStatus {
  Borrador = 1,
  Cotizado = 2,
  Autorizado = 3,
  EnReparacion = 4,
  RecibidoConforme = 5,
  FacturadoCxP = 6,
  Rechazado = 7
}

export enum WorkshopAppointmentStatus {
  Programada = 1,
  Confirmada = 2,
  UnidadEnPatio = 3,
  OrdenGenerada = 4,
  Cancelada = 5,
  NoSePresento = 6
}

export enum RequisitionStatus {
  Borrador = 1,
  Solicitada = 2,
  Aprobada = 3,
  ConvertidaAOrden = 4,
  SurtidaParcial = 5,
  SurtidaTotal = 6,
  Rechazada = 7,
  Cancelada = 8
}

export enum PurchaseOrderStatus {
  Borrador = 1,
  PorAutorizar = 2,
  Autorizada = 3,
  EnviadaProveedor = 4,
  RecibidaParcial = 5,
  Completada = 6,
  Rechazada = 7,
  Cancelada = 8
}

export enum VendorQuotationStatus {
  Borrador = 1,
  Enviada = 2,
  EnRevision = 3,
  Seleccionada = 4,
  Rechazada = 5
}

export enum PurchaseDestinationType {
  Unidad = 1,
  Taller = 2,
  Almacen = 3,
  Administrativo = 4
}

export enum TravelExpenseStatus {
  Borrador = 1,
  Solicitado = 2,
  Autorizado = 3,
  Dispersado = 4,
  EnComprobacion = 5,
  Comprobado = 6,
  Liquidado = 7,
  Cancelado = 8
}

export enum TravelExpenseCategory {
  Combustible = 1,
  CasetasPeaje = 2,
  AlimentosHospedaje = 3,
  ManiobrasCarga = 4,
  PensionesPatio = 5,
  ReparacionesMenoresCarretera = 6,
  Otros = 7
}

export enum ExpenseDocumentType {
  CfdiFactura = 1,
  TicketFiscal = 2,
  ReciboSinComprobante = 3
}

export enum VerificationStatus {
  Pendiente = 1,
  Aprobado = 2,
  Rechazado = 3
}

export enum DisbursementMethod {
  SpeiTransfer = 1,
  TarjetaCorporativa = 2,
  EfectivaleMonedero = 3,
  EfectivoCajaChica = 4
}

export enum PodDocumentType {
  RemisionSelladaCliente = 1,
  CartaPorteOriginalSellada = 2,
  TicketBasculaDescarga = 3,
  HojaInspeccionDescarga = 4,
  FotoRampaManiobras = 5,
  CertificadoCalidadTemperatura = 6,
  ActaDiscrepanciaOMerma = 7
}

export enum PodAuditStatus {
  PendienteRecepcion = 1,
  RecibidoDigital = 2,
  EnAuditoriaCalidad = 3,
  AprobadoParaFacturacion = 4,
  RechazadoPorIlegible = 5,
  EnAclaracionDiscrepancia = 6
}

export enum DeliveryDiscrepancyType {
  SinDiscrepancia = 0,
  FaltanteMercancia = 1,
  DanoOMercanciaRota = 2,
  SobranteNoEspecificado = 3,
  RechazoTotalCarga = 4,
  SelloSeguridadViolado = 5
}
