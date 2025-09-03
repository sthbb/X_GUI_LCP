import { TypeChecker } from "./TypeChecker.js";
import { Expression } from "./Expression.js";
import { JSONParser } from "./JSONParser.js";
import { Identity } from "./Identity.js";
import { Notification } from "./Notification.js";
import { Storage } from "./Storage.js";
import { Auth } from "./Auth.js";
import { SSO } from "./SSO.js";
import { request } from "./request.js";

import {
  cloneUnwrap,
  clearAllProps,
  mergeScopedData,
  mergeScopedDataRefreshSub,
  overrideScopedData,
  overrideScopedDataRefreshSub,
  assignScopedData,
  assignScopedDataRefreshSub,
  merge,
} from "./objectMerge.js";

import { cloneDeep as _cloneDeep } from "lodash-es";
const cloneDeep = (obj) => _cloneDeep(obj);

//模拟休眠函数
const sleep = (second) => {
  return new Promise((resolve, reject) => {
    window.setTimeout(() => {
      resolve();
    }, second);
  });
};

export {
  TypeChecker,
  Expression,
  JSONParser,
  Identity,
  Notification,
  Storage,
  Auth,
  SSO,
  request,
  cloneUnwrap,
  clearAllProps,
  mergeScopedData,
  mergeScopedDataRefreshSub,
  overrideScopedData,
  overrideScopedDataRefreshSub,
  assignScopedData,
  assignScopedDataRefreshSub,
  merge,
  cloneDeep,
  sleep,
};
