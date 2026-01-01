<template>
  <div class="text-center q-mt-md">
    <div class="text-h4">TomTom Map Ex3</div>
    <div class="text-h6">show map with marker</div>
    <div>
      <q-input
        class="q-ma-lg text-h5"
        placeholder="enter current address"
        id="address"
        v-model="state.address"
      />
      <br />
    </div>
    <q-btn label="Gen Map" @click="genMap" class="q-mb-md" style="width: 30vw" />
    <div
      style="height: 50vh; width: 90vw; margin-left: 5vw; border: solid"
      ref="mapRef"
      v-show="state.showmap === true"
    ></div>
  </div>
</template>

<script>
import { ref, reactive } from 'vue'

export default {
  name: 'MapEx3',
  setup() {
    const mapRef = ref(null)
    let state = reactive({
      status: '',
      address: 'N5Y 5R6', // Default postal code
      showmap: false,
    })

    const genMap = async () => {
      try {
        state.showmap = true
        const tt = window.tt

        // Format the address for better results - add Canada for postal codes
        let searchAddress = state.address
        if (state.address.match(/^[A-Za-z]\d[A-Za-z][\s-]?\d[A-Za-z]\d$/)) {
          searchAddress = `${state.address}, Canada`
        }

        // Using OpenStreetMap for geocoding
        let url = `https://nominatim.openstreetmap.org/search?format=json&q=${encodeURIComponent(searchAddress)}&countrycodes=ca&limit=1`
        let response = await fetch(url)
        let payload = await response.json()
        let lat = parseFloat(payload[0].lat)
        let lon = parseFloat(payload[0].lon)

        // Create TomTom map
        let map = tt.map({
          key: 'Hyxyimv7jPnUdwKFnzcAcAcjaUQEWPzB',
          container: mapRef.value,
          source: 'vector/1/basic-main',
          center: [lon, lat],
          zoom: 8,
        })

        map.addControl(new tt.FullscreenControl())
        map.addControl(new tt.NavigationControl())

        // Add marker and popup
        let marker = new tt.Marker().setLngLat([lon, lat]).addTo(map)
        let popupOffset = 25
        let popup = new tt.Popup({ offset: popupOffset })
        popup.setHTML(
          `<div id="popup">Some interesting info about ${state.address} goes here</div>`,
        )
        marker.setPopup(popup)
      } catch (err) {
        state.status = err.message
      }
    }

    return {
      mapRef,
      state,
      genMap,
    }
  },
}
</script>
