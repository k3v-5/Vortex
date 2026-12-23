import { useState } from 'react';
import {
  CreateCountryRequest,
  CreateStateProvinceRequest,
  CreatePostalCodeSettlementRequest,
  RegisterCoordinatesRequest,
  CreateLogisticsCorridorRequest,
  CreateSoilTerrainTypeRequest,
  CreateGeographicAddressRequest,
  LogisticsCorridorDto,
} from './types';

export const useGeographicTerritoryForms = () => {
  const [showCountryModal, setShowCountryModal] = useState<boolean>(false);
  const [countryForm, setCountryForm] = useState<CreateCountryRequest>({
    code: '',
    iso2Code: '',
    name: '',
    continent: 'América del Norte',
    phonePrefix: '+',
    currencyCode: 'MXN',
  });

  const [showStateModal, setShowStateModal] = useState<boolean>(false);
  const [stateForm, setStateForm] = useState<CreateStateProvinceRequest>({
    countryId: 1,
    countryCode: 'MEX',
    satStateCode: '',
    name: '',
    nissanCode: '',
    capitalCity: '',
  });

  const [showSettlementModal, setShowSettlementModal] = useState<boolean>(false);
  const [settlementForm, setSettlementForm] = useState<CreatePostalCodeSettlementRequest>({
    municipalityId: 0,
    stateProvinceCode: '',
    postalCode: '',
    settlementName: '',
    settlementType: 'Colonia',
    zoneType: 'Urbana',
    satColoniaCode: '',
  });

  const [showCoordinatesModal, setShowCoordinatesModal] = useState<boolean>(false);
  const [coordinatesForm, setCoordinatesForm] = useState<RegisterCoordinatesRequest>({
    entityType: 'PATIO',
    entityReference: '',
    latitude: 25.6866,
    longitude: -100.3161,
    altitudeMeters: 540,
    geocodingSource: 'GPS_TELEMATICS',
    reverseGeocodeAddress: '',
    accuracyRadiusMeters: 5,
  });

  const [showCorridorModal, setShowCorridorModal] = useState<boolean>(false);
  const [corridorForm, setCorridorForm] = useState<CreateLogisticsCorridorRequest>({
    code: '',
    name: '',
    originHub: '',
    destinationHub: '',
    highwayClassification: '',
    distanceKm: 0,
    estimatedTollCostMxn: 0,
    maxSpeedKmh: 0,
    isHazmatPermitted: true,
    allowsDoubleArticulatedFull: true,
    requiresExecutiveSwitchApproval: false,
  });

  const [showSwitchModal, setShowSwitchModal] = useState<boolean>(false);
  const [selectedCorridorToSwitch, setSelectedCorridorToSwitch] = useState<LogisticsCorridorDto | null>(null);
  const [switchReason, setSwitchReason] = useState<string>('');
  const [switchSupervisorNotes, setSwitchSupervisorNotes] = useState<string>('');

  const [showSoilModal, setShowSoilModal] = useState<boolean>(false);
  const [soilForm, setSoilForm] = useState<CreateSoilTerrainTypeRequest>({
    code: '',
    description: '',
    terrainCategory: '',
    rollingResistanceFactor: 1.0,
    tireWearImpactFactor: 1.0,
    requiresAllTerrainTractor: false,
  });

  const [showAddressModal, setShowAddressModal] = useState<boolean>(false);
  const [addressForm, setAddressForm] = useState<CreateGeographicAddressRequest>({
    targetEntity: 'PATIO',
    targetEntityId: 0,
    street: '',
    exteriorNumber: '',
    interiorNumber: '',
    postalCode: '',
    settlementName: '',
    municipalityName: '',
    stateProvinceName: '',
    countryCode: '',
    latitude: 25.6866,
    longitude: -100.3161,
    addressType: '',
    deliveryAccessNotes: '',
  });

  const resetCountryForm = () => {
    setCountryForm({
      code: '',
      iso2Code: '',
      name: '',
      continent: 'América del Norte',
      phonePrefix: '+',
      currencyCode: 'MXN',
    });
  };

  const resetStateForm = (defaultCountryCode = 'MEX') => {
    setStateForm({
      countryId: 1,
      countryCode: defaultCountryCode,
      satStateCode: '',
      name: '',
      nissanCode: '',
      capitalCity: '',
    });
  };

  const resetSettlementForm = () => {
    setSettlementForm({
      municipalityId: 0,
      stateProvinceCode: '',
      postalCode: '',
      settlementName: '',
      settlementType: 'Colonia',
      zoneType: 'Urbana',
      satColoniaCode: '',
    });
  };

  const resetCoordinatesForm = () => {
    setCoordinatesForm({
      entityType: 'PATIO',
      entityReference: '',
      latitude: 25.6866,
      longitude: -100.3161,
      altitudeMeters: 540,
      geocodingSource: 'GPS_TELEMATICS',
      reverseGeocodeAddress: '',
      accuracyRadiusMeters: 5,
    });
  };

  const resetCorridorForm = () => {
    setCorridorForm({
      code: '',
      name: '',
      originHub: '',
      destinationHub: '',
      highwayClassification: '',
      distanceKm: 0,
      estimatedTollCostMxn: 0,
      maxSpeedKmh: 0,
      isHazmatPermitted: true,
      allowsDoubleArticulatedFull: true,
      requiresExecutiveSwitchApproval: false,
    });
  };

  const resetSwitchForm = () => {
    setSelectedCorridorToSwitch(null);
    setSwitchReason('');
    setSwitchSupervisorNotes('');
  };

  const resetSoilForm = () => {
    setSoilForm({
      code: '',
      description: '',
      terrainCategory: '',
      rollingResistanceFactor: 1.0,
      tireWearImpactFactor: 1.0,
      requiresAllTerrainTractor: false,
    });
  };

  const resetAddressForm = () => {
    setAddressForm({
      targetEntity: 'PATIO',
      targetEntityId: 0,
      street: '',
      exteriorNumber: '',
      interiorNumber: '',
      postalCode: '',
      settlementName: '',
      municipalityName: '',
      stateProvinceName: '',
      countryCode: '',
      latitude: 25.6866,
      longitude: -100.3161,
      addressType: '',
      deliveryAccessNotes: '',
    });
  };

  return {
    showCountryModal,
    setShowCountryModal,
    countryForm,
    setCountryForm,
    resetCountryForm,
    showStateModal,
    setShowStateModal,
    stateForm,
    setStateForm,
    resetStateForm,
    showSettlementModal,
    setShowSettlementModal,
    settlementForm,
    setSettlementForm,
    resetSettlementForm,
    showCoordinatesModal,
    setShowCoordinatesModal,
    coordinatesForm,
    setCoordinatesForm,
    resetCoordinatesForm,
    showCorridorModal,
    setShowCorridorModal,
    corridorForm,
    setCorridorForm,
    resetCorridorForm,
    showSwitchModal,
    setShowSwitchModal,
    selectedCorridorToSwitch,
    setSelectedCorridorToSwitch,
    switchReason,
    setSwitchReason,
    switchSupervisorNotes,
    setSwitchSupervisorNotes,
    resetSwitchForm,
    showSoilModal,
    setShowSoilModal,
    soilForm,
    setSoilForm,
    resetSoilForm,
    showAddressModal,
    setShowAddressModal,
    addressForm,
    setAddressForm,
    resetAddressForm,
  };
};
