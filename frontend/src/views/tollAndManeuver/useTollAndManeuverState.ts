import { useState } from 'react';
import {
  TollBoothDto,
  CreateTollBoothRequest,
  VehicleTollTagDto,
  RegisterVehicleTollTagRequest,
  TollCrossingTransactionDto,
  RecordTollCrossingRequest,
  LoadingUnloadingManeuverVoucherDto,
  CreateManeuverVoucherRequest,
  TollInvoiceReconciliationDto,
  RunTollInvoiceReconciliationRequest,
  TollAndManeuverSummaryDto,
} from '../../types/modular-engine';

export type TollAndManeuverTab = 'booths' | 'tags_crossings' | 'maneuvers' | 'reconciliation';

export const useTollAndManeuverState = () => {
  const [activeTab, setActiveTab] = useState<TollAndManeuverTab>('booths');
  const [summary, setSummary] = useState<TollAndManeuverSummaryDto | null>(null);
  const [booths, setBooths] = useState<TollBoothDto[]>([]);
  const [tags, setTags] = useState<VehicleTollTagDto[]>([]);
  const [crossings, setCrossings] = useState<TollCrossingTransactionDto[]>([]);
  const [maneuvers, setManeuvers] = useState<LoadingUnloadingManeuverVoucherDto[]>([]);
  const [reconciliations, setReconciliations] = useState<TollInvoiceReconciliationDto[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [selectedAxleConfig, setSelectedAxleConfig] = useState<number>(5);

  const [showBoothModal, setShowBoothModal] = useState<boolean>(false);
  const [showTagModal, setShowTagModal] = useState<boolean>(false);
  const [showCrossingModal, setShowCrossingModal] = useState<boolean>(false);
  const [showManeuverModal, setShowManeuverModal] = useState<boolean>(false);
  const [showReconciliationModal, setShowReconciliationModal] = useState<boolean>(false);

  const [boothForm, setBoothForm] = useState<CreateTollBoothRequest>({
    boothCode: '',
    boothName: '',
    highwayRoute: '',
    highwaySegment: '',
    concessionaireName: '',
    concessionaireRfc: '',
    latitude: 20.5888,
    longitude: -100.3899,
    kilometerMarker: 120.0,
    rateAxles2: 0,
    rateAxles3: 0,
    rateAxles5: 0,
    rateAxles6: 0,
    rateAxles8: 0,
    rateAxles9: 0,
    vatRate: 16,
    iaveSctCode: '',
  });

  const [tagForm, setTagForm] = useState<RegisterVehicleTollTagRequest>({
    unitId: 0,
    economicNumber: '',
    tagProvider: 'IAVE',
    tagCardNumber: '',
    accountNumber: '',
    tagModality: 'POSTPAGO',
    creditLimitAmount: 0,
    systemNotes: '',
  });

  const [crossingForm, setCrossingForm] = useState<RecordTollCrossingRequest>({
    vehicleTollTagId: 0,
    tagCardNumber: '',
    unitId: 0,
    economicNumber: '',
    operatorId: 0,
    operatorName: '',
    tripAssignmentId: 0,
    tripAssignmentFolio: '',
    tollBoothId: 0,
    boothCode: '',
    boothName: '',
    laneNumber: '',
    crossingTimestampUtc: new Date().toISOString(),
    billedAxlesCount: 5,
    expectedAmount: 0,
    chargedAmount: 0,
    paymentMethod: 'TAG_ELECTRONICO',
    authorizationFolio: '',
    tagProvider: 'IAVE',
    isAuthorizedRoute: true,
  });

  const [maneuverForm, setManeuverForm] = useState<CreateManeuverVoucherRequest>({
    tripAssignmentFolio: '',
    unitId: 0,
    economicNumber: '',
    operatorId: 0,
    operatorName: '',
    maneuverType: 'DESCARGA_EN_BODEGA',
    locationFacilityName: '',
    cityAndState: '',
    vendorId: 0,
    vendorName: '',
    vendorRfc: '',
    subtotalAmount: 0,
    vatAmount: 0,
    vatWithholdingAmount: 0,
    totalAmount: 0,
    billToCustomer: true,
    customerInvoiceFolio: '',
    authorizedBy: '',
    evidencePhotoUrl: '',
    intermodalContainerNumber: '',
  });

  const [reconciliationForm, setReconciliationForm] = useState<RunTollInvoiceReconciliationRequest>({
    tagProvider: 'IAVE',
    supplierInvoiceFolio: '',
    supplierInvoiceUuid: '',
    invoiceDateUtc: new Date().toISOString(),
    periodStartDateUtc: new Date(Date.now() - 30 * 86400000).toISOString(),
    periodEndDateUtc: new Date().toISOString(),
    totalInvoiceAmount: 0,
    resolutionNotes: '',
  });

  return {
    activeTab, setActiveTab,
    summary, setSummary,
    booths, setBooths,
    tags, setTags,
    crossings, setCrossings,
    maneuvers, setManeuvers,
    reconciliations, setReconciliations,
    loading, setLoading,
    error, setError,
    searchTerm, setSearchTerm,
    selectedAxleConfig, setSelectedAxleConfig,
    showBoothModal, setShowBoothModal,
    showTagModal, setShowTagModal,
    showCrossingModal, setShowCrossingModal,
    showManeuverModal, setShowManeuverModal,
    showReconciliationModal, setShowReconciliationModal,
    boothForm, setBoothForm,
    tagForm, setTagForm,
    crossingForm, setCrossingForm,
    maneuverForm, setManeuverForm,
    reconciliationForm, setReconciliationForm,
  };
};

export type TollAndManeuverState = ReturnType<typeof useTollAndManeuverState>;
