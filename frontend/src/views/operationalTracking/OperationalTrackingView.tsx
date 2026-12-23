import React from 'react';
import { getActiveCompanyId } from '../../api/client';
import { TripTrackingView } from '../TripTrackingView';
import type { OperationalTrackingViewProps } from './types';

export const OperationalTrackingView: React.FC<OperationalTrackingViewProps> = ({
  companyId = getActiveCompanyId(),
}) => <TripTrackingView companyId={companyId} initialWorkspace="operational" />;

export default OperationalTrackingView;
