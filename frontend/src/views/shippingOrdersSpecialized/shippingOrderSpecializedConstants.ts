export const cargoSectorOptions = [
  { value: 'GENERAL', label: 'General / Carga Seca' },
  { value: 'COFEPRIS', label: 'COFEPRIS (Sanitario / Farma)' },
  { value: 'INTERNATIONAL', label: 'Internacional (In-Bond / IMMEX)' },
  { value: 'CHEMICAL_TANKER', label: 'Cisterna / Pipa Química o Alimentos' },
];

export const packagingTypeOptions = [
  { value: 'PALLET', label: 'Tarima / Pallet' },
  { value: 'CONTAINER', label: 'Contenedor' },
  { value: 'DRUM', label: 'Tambor / Bidón' },
  { value: 'TANK', label: 'Tanque / Cisterna' },
  { value: 'BULK', label: 'A Granel' },
];

export const customsOfficeOptions = [
  { value: '240', label: '240 - Nuevo Laredo, Tamps.' },
  { value: '800', label: '800 - Colombia, N.L.' },
  { value: '260', label: '260 - Reynosa, Tamps.' },
  { value: '430', label: '430 - Veracruz, Ver.' },
  { value: '370', label: '370 - Manzanillo, Col.' },
];

export const customsRegimeOptions = [
  { value: 'A1', label: 'A1 - Importación Definitiva' },
  { value: 'IN', label: 'IN - Importación Temporal IMMEX' },
  { value: 'T3', label: 'T3 - Tránsito Interno' },
  { value: 'T7', label: 'T7 - Tránsito Internacional' },
];

export const tankerTypeOptions = [
  { value: 'ISOTANK', label: 'Isotanque ISO 20ft' },
  { value: 'SANITARY_STAINLESS', label: 'Inoxidable Sanitario 316L' },
  { value: 'CHEMICAL_ALUMINUM', label: 'Aluminio Químico' },
  { value: 'ASPHALT', label: 'Asfáltica / Térmica' },
];

export const specializedCatalogBrowsers = [
  { key: 'brw-pedidos-pendientes-facturar', label: 'Pedidos Pendientes Facturar' },
  { key: 'brw-modificaciones-tarifas-pedido', label: 'Modificaciones de Tarifas' },
  { key: 'brw-productos-especializados-pedido', label: 'Productos Especializados' },
  { key: 'brw-cargas-cofepris-farmaceuticas', label: 'Cargas COFEPRIS' },
  { key: 'brw-mercancia-internacional-immex', label: 'Mercancía Internacional IMMEX' },
  { key: 'brw-pipas-quimicos-alimentos', label: 'Cisternas y Pipas' },
  { key: 'brw-paradas-recoleccion-multiruta', label: 'Paradas de Recolección' },
];
