import {
  CartaPorte31ComprobanteDto,
  CartaPorteCancellationLogDto,
  CartaPorteSummaryDto,
  CreateCartaPorteComprobanteDto,
  AddCartaPorteLocationDto,
  AddCartaPorteStretchDto,
  AddCartaPorteGoodItemDto,
  StampCartaPorte31Dto,
  CancelCartaPorte31Dto,
  CartaPorte31Status,
  CartaPorteLocationType,
} from '../../types/modular-engine';

export type {
  CartaPorte31ComprobanteDto,
  CartaPorteCancellationLogDto,
  CartaPorteSummaryDto,
  CreateCartaPorteComprobanteDto,
  AddCartaPorteLocationDto,
  AddCartaPorteStretchDto,
  AddCartaPorteGoodItemDto,
  StampCartaPorte31Dto,
  CancelCartaPorte31Dto,
  CartaPorte31Status,
  CartaPorteLocationType,
};

export interface CartaPorte31ViewProps {
  companyId?: number;
}

export type CartaPorteActiveTab =
  | 'comprobantes'
  | 'timbrado'
  | 'ubicaciones'
  | 'mercancias'
  | 'tramos'
  | 'cancelaciones';

export interface CartaPorteMessage {
  text: string;
  type: 'success' | 'error';
}
