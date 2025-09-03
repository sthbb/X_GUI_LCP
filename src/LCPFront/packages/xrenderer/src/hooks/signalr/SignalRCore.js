/**
 * Created by DingLiangLiang on 2020/9/1.
 */
"use strict";
//import Vue from 'vue'
import * as signalR from "@microsoft/signalr";
import { SEventBus } from "./SEventBus.js";
import {
  SIGNAL_R_KEY,
  //SIGNAL_R_BUS_KEY
} from "./SignalRKeys.js";

export default {
  bus: SEventBus.bus,
  install: function (app, options) {
    //Vue.prototype.$signalR = this;
    //Vue.prototype.$bus = this.bus;
    //this.start(Vue);
    app.provide(SIGNAL_R_KEY, this);
    //app.provide(SIGNAL_R_BUS_KEY, this.bus);
    this.start(app);
  },
  connection: new signalR.HubConnectionBuilder()
    .withUrl("signalr/hubs")
    .configureLogging(signalR.LogLevel.Information)
    .withAutomaticReconnect([
      0,
      2000,
      5 * 1000,
      10 * 1000,
      30 * 1000,
      60 * 1000,
      120 * 1000,
      120 * 1000,
      120 * 1000,
    ])

    .build(),
  start: function (app) {
    this.connection
      .start()
      .then((o) => {
        console.log(this.connection.state);
        this.bus.emit("signalR_Status", this.connection.state);
      })
      .catch((err) => console.error(err));

    this.connection.onclose(async (error) => {
      console.error("signalR connection closed. error: ", error);
      //await this.connection.start();
      this.bus.emit("signalR_Status", "Disconnected");
    });

    this.connection.onreconnected((connectionId) => {
      console.log(this.connection.state);
      console.assert(
        this.connection.state === signalR.HubConnectionState.Connected
      );
      this.bus.emit("signalR_Status", this.connection.state);
    });
  },
  invokeMethod: function (methodName, args) {
    this.connection.invoke(methodName, args).catch((err) => console.error(err));
  },
  //加入ServiceMonitor组并订阅PerformanceInfo消息
  startServiceMonitorListener: function (groupName, funcName) {
    if (this.connection.state !== signalR.HubConnectionState.Connected) return;
    this.invokeMethod("JoinGroup", groupName);
    this.connection.off(funcName);
    this.connection.on(funcName, (res) => {
      // console.log(res)
      this.bus.emit(funcName, res);
    });
    console.log("add   ServiceMonitorListener");
  },
  stopServiceMonitorListener: function (groupName, funcName) {
    if (this.connection.state !== signalR.HubConnectionState.Connected) return;
    this.invokeMethod("LeveGroup", groupName);
    this.connection.off(funcName);
    console.log("stop   ServiceMonitorListener");
  },
};
