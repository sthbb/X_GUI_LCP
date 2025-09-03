import CustomWidget from "./customWidget";
import inputFileId from "./inputFileId";
import CStripGenerateModal from "./stripgeneratemodal";
import CStripHistModal from "./striphistmodal";
import CustomInputFile from "./customInputFile";
import CustomOutputFile from "./customOutputFile";
import RecipeParamCards from "./recipeParamCard";
import CustomInputSelect from "./inputselect";
import CBpmTrace from "./bpm/bpmTrace";
import CBpmTimeline from "./bpm/bpmTimeline";



const widgets = {
  "custom-widget": CustomWidget,
  "c-input-fileid": inputFileId,
  "c-strip-generate-modal": CStripGenerateModal,
  "c-striphist-modal": CStripHistModal,
  "custom-input-file": CustomInputFile,
  "custom-outputRecipe-file": CustomOutputFile,
  "custom-recipe-card": RecipeParamCards,
  "custom-input-select": CustomInputSelect,
  "c-bpm-trace": CBpmTrace,
  "c-bpm-timeline": CBpmTimeline
};

export default widgets;
