<template>
  <div class="text-center q-mt-md">
    <div class="text-h4">3 Closest Stores</div>
    <div>
      <q-input
        class="q-ma-lg text-h5"
        placeholder="enter current address"
        id="address"
        v-model="state.address"
      />
      <br />
    </div>
    <q-btn label="3 CLOSEST" @click="findClosestStores" class="q-mb-md" style="width: 30vw" />
    <div
      style="height: 50vh; width: 90vw; margin-left: 5vw; border: solid"
      ref="mapRef"
      v-show="state.showmap === true"
    ></div>
    <div class="status q-mt-md text-subtitle2 text-negative" v-if="state.status">
      {{ state.status }}
    </div>
  </div>
</template>

<script>
import { ref, reactive } from 'vue'

export default {
  name: 'StoreLocator',
  setup() {
    const mapRef = ref(null)
    let state = reactive({
      status: '',
      address: 'N5Y 5R6', // Changed from N5X-2C1 to remove dash
      showmap: false,
    })

    const findClosestStores = async () => {
      try {
        state.status = 'Finding stores...'
        state.showmap = true
        const tt = window.tt

        // Step 1: Get lat/lon from geocoding (using our working OpenStreetMap)
        let searchAddress = state.address
        // Clean up postal code - remove dashes and add proper spacing
        if (state.address.match(/^[A-Za-z]\d[A-Za-z][\s-]?\d[A-Za-z]\d$/)) {
          // Canadian postal code - format it properly
          let cleanCode = state.address.replace(/[-\s]/g, '') // Remove dashes and spaces
          let formattedCode = cleanCode.substring(0, 3) + ' ' + cleanCode.substring(3) // Add space in middle
          searchAddress = `${formattedCode}, Ontario, Canada`
        }

        let geoUrl = `https://nominatim.openstreetmap.org/search?format=json&q=${encodeURIComponent(searchAddress)}&countrycodes=ca&limit=1`
        let geoResponse = await fetch(geoUrl)
        let geoPayload = await geoResponse.json()

        if (!geoPayload || geoPayload.length === 0) {
          state.status = 'Address not found'
          return
        }

        let lat = parseFloat(geoPayload[0].lat)
        let lon = parseFloat(geoPayload[0].lon)

        // Step 2: Get 3 closest stores from our API
        let storeUrl = `https://localhost:7193/api/Store/${lat}/${lon}`
        let storeResponse = await fetch(storeUrl)

        if (!storeResponse.ok) {
          throw new Error(`Store API error: ${storeResponse.status}`)
        }

        let threeStores = await storeResponse.json()

        console.log('API returned stores:', threeStores) // Debug line

        if (!threeStores || threeStores.length === 0) {
          state.status = 'No stores found'
          return
        }

        console.log(`Found ${threeStores.length} stores:`, threeStores) // Debug line

        // Step 3: Create map centered on the search address
        let map = tt.map({
          key: 'Hyxyimv7jPnUdwKFnzcAcAcjaUQEWPzB',
          container: mapRef.value,
          source: 'vector/1/basic-main',
          center: [lon, lat],
          zoom: 10,
        })

        map.addControl(new tt.FullscreenControl())
        map.addControl(new tt.NavigationControl())

        // Step 4: Add markers for each of the 3 closest stores (as per PDF)
        threeStores.forEach((store) => {
          let marker = new tt.Marker().setLngLat([store.longitude, store.latitude]).addTo(map)

          let popupOffset = 25
          let popup = new tt.Popup({ offset: popupOffset })
          popup.setHTML(
            `<div id="popup">Store#: ${store.id}</div><div>${store.street}, ${store.city}<br/>${store.distance.toFixed(2)} mi</div>`,
          )
          marker.setPopup(popup)
        })

        state.status = `Found ${threeStores.length} closest stores`
      } catch (err) {
        console.log(err)
        state.status = `Error: ${err.message}`
      }
    }

    return {
      mapRef,
      state,
      findClosestStores,
    }
  },
}
</script>
