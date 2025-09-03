import flexDirectionRow from '@/assets/flex/row.svg';
import flexDirectionColumn from '@/assets/flex/column.svg';
import flexDirectionrowReverse from '@/assets/flex/rowReverse.svg';
import flexDirectionColumnReverse from '@/assets/flex/columnReverse.svg';

import justifyContentFlexStart from '@/assets/flex/row/flexStart.svg';
import justifyContentFlexCenter from '@/assets/flex/row/center.svg';
import justifyContentFlexEnd from '@/assets/flex/row/flexEnd.svg';
import justifyContentSpaceAround from '@/assets/flex/row/spaceAround.svg';
import justifyContentSpaceBetween from '@/assets/flex/row/spaceBetween.svg';

import alignItemFlexStart from '@/assets/flex/column/flexStart.svg';
import alignItemFlexCenter from '@/assets/flex/column/center.svg';
import alignItemFlexEnd from '@/assets/flex/column/flexEnd.svg';
import alignItemBaseline from '@/assets/flex/column/baseline.svg';
import alignItemStretch from '@/assets/flex/column/stretch.svg';

const flexDirection = [
    { img:flexDirectionRow, name:'row' },
    { img:flexDirectionColumn, name:'column' },
    { img:flexDirectionrowReverse, name:'row-reverse' },
    { img:flexDirectionColumnReverse, name:'column-reverse' }
]
const justifyContent = [
    { img:justifyContentFlexStart, name:'flex-start' },
    { img:justifyContentFlexCenter, name:'center' },
    { img:justifyContentFlexEnd, name:'flex-end' },
    { img:justifyContentSpaceBetween, name:'space-around' },
    { img:justifyContentSpaceAround, name:'space-between' }
]
const alignItems = [
    { img:alignItemFlexStart, name:'flex-start' },
    { img:alignItemFlexCenter, name:'center' },
    { img:alignItemFlexEnd, name:'flex-end' },
    { img:alignItemBaseline, name:'baseline' },
    { img:alignItemStretch, name:'stretch' }
]

export {
    flexDirection,
    justifyContent,
    alignItems
}