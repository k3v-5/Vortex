import { useState } from 'react';
import {
  type ProcurementOrderDto,
  type PurchaseRequisitionDto,
  PurchaseDestinationType,
} from './types';

export const useProcurementForms = () => {
  const [showNewRequisitionModal, setShowNewRequisitionModal] = useState<boolean>(false);
  const [showNewOrderModal, setShowNewOrderModal] = useState<boolean>(false);
  const [showApproveOrderModal, setShowApproveOrderModal] = useState<boolean>(false);
  const [showConvertModal, setShowConvertModal] = useState<boolean>(false);
  const [showFulfillModal, setShowFulfillModal] = useState<boolean>(false);

  const [selectedOrder, setSelectedOrder] = useState<ProcurementOrderDto | null>(null);
  const [selectedRequisition, setSelectedRequisition] = useState<PurchaseRequisitionDto | null>(null);

  // Requisition form
  const [reqEmployeeId, setReqEmployeeId] = useState<number>(0);
  const [reqEmployeeName, setReqEmployeeName] = useState<string>('');
  const [reqDepartment, setReqDepartment] = useState<string>('');
  const [reqDestinationType, setReqDestinationType] = useState<PurchaseDestinationType>(PurchaseDestinationType.Taller);
  const [reqTargetUnit, setReqTargetUnit] = useState<string>('');
  const [reqCostCenter, setReqCostCenter] = useState<string>('');
  const [reqJustification, setReqJustification] = useState<string>('');
  const [reqItemCode, setReqItemCode] = useState<string>('');
  const [reqItemDesc, setReqItemDesc] = useState<string>('');
  const [reqItemQty, setReqItemQty] = useState<number>(1);
  const [reqItemPrice, setReqItemPrice] = useState<number>(0);

  // Order form
  const [orderVendorId, setOrderVendorId] = useState<number>(0);
  const [orderVendorName, setOrderVendorName] = useState<string>('');
  const [orderVendorRfc, setOrderVendorRfc] = useState<string>('');
  const [orderVendorEmail, setOrderVendorEmail] = useState<string>('');
  const [orderVendorPhone, setOrderVendorPhone] = useState<string>('');
  const [orderDestinationType, setOrderDestinationType] = useState<PurchaseDestinationType>(PurchaseDestinationType.Taller);
  const [orderTargetUnit, setOrderTargetUnit] = useState<string>('');
  const [orderCostCenter, setOrderCostCenter] = useState<string>('');
  const [orderObservations, setOrderObservations] = useState<string>('');
  const [orderItemCode, setOrderItemCode] = useState<string>('');
  const [orderItemDesc, setOrderItemDesc] = useState<string>('');
  const [orderItemQty, setOrderItemQty] = useState<number>(1);
  const [orderItemPrice, setOrderItemPrice] = useState<number>(0);
  const [orderItemUnit, setOrderItemUnit] = useState<string>('PZA');
  const [orderItemWarehouseId, setOrderItemWarehouseId] = useState<number>(0);
  const [orderDeliveryDays, setOrderDeliveryDays] = useState<number>(3);
  const [orderTerms, setOrderTerms] = useState<string>('');

  // Convert form
  const [convertVendorId, setConvertVendorId] = useState<number>(0);
  const [convertVendorName, setConvertVendorName] = useState<string>('');
  const [convertVendorRfc, setConvertVendorRfc] = useState<string>('');
  const [convertVendorEmail, setConvertVendorEmail] = useState<string>('');
  const [convertVendorPhone, setConvertVendorPhone] = useState<string>('');
  const [convertPaymentTerms, setConvertPaymentTerms] = useState<string>('');

  // Approval form
  const [authorizerUser, setAuthorizerUser] = useState<string>('');
  const [isSecondApproval, setIsSecondApproval] = useState<boolean>(false);
  const [approvalNotes, setApprovalNotes] = useState<string>('');

  // Fulfillment form
  const [fulfillQty, setFulfillQty] = useState<number>(1);
  const [warehouseUser, setWarehouseUser] = useState<string>('');

  return {
    showNewRequisitionModal,
    setShowNewRequisitionModal,
    showNewOrderModal,
    setShowNewOrderModal,
    showApproveOrderModal,
    setShowApproveOrderModal,
    showConvertModal,
    setShowConvertModal,
    showFulfillModal,
    setShowFulfillModal,
    selectedOrder,
    setSelectedOrder,
    selectedRequisition,
    setSelectedRequisition,
    reqEmployeeId,
    setReqEmployeeId,
    reqEmployeeName,
    setReqEmployeeName,
    reqDepartment,
    setReqDepartment,
    reqDestinationType,
    setReqDestinationType,
    reqTargetUnit,
    setReqTargetUnit,
    reqCostCenter,
    setReqCostCenter,
    reqJustification,
    setReqJustification,
    reqItemCode,
    setReqItemCode,
    reqItemDesc,
    setReqItemDesc,
    reqItemQty,
    setReqItemQty,
    reqItemPrice,
    setReqItemPrice,
    orderVendorId,
    setOrderVendorId,
    orderVendorName,
    setOrderVendorName,
    orderVendorRfc,
    setOrderVendorRfc,
    orderVendorEmail,
    setOrderVendorEmail,
    orderVendorPhone,
    setOrderVendorPhone,
    orderDestinationType,
    setOrderDestinationType,
    orderTargetUnit,
    setOrderTargetUnit,
    orderCostCenter,
    setOrderCostCenter,
    orderObservations,
    setOrderObservations,
    orderItemCode,
    setOrderItemCode,
    orderItemDesc,
    setOrderItemDesc,
    orderItemQty,
    setOrderItemQty,
    orderItemPrice,
    setOrderItemPrice,
    orderItemUnit,
    setOrderItemUnit,
    orderItemWarehouseId,
    setOrderItemWarehouseId,
    orderDeliveryDays,
    setOrderDeliveryDays,
    orderTerms,
    setOrderTerms,
    convertVendorId,
    setConvertVendorId,
    convertVendorName,
    setConvertVendorName,
    convertVendorRfc,
    setConvertVendorRfc,
    convertVendorEmail,
    setConvertVendorEmail,
    convertVendorPhone,
    setConvertVendorPhone,
    convertPaymentTerms,
    setConvertPaymentTerms,
    authorizerUser,
    setAuthorizerUser,
    isSecondApproval,
    setIsSecondApproval,
    approvalNotes,
    setApprovalNotes,
    fulfillQty,
    setFulfillQty,
    warehouseUser,
    setWarehouseUser,
  };
};
